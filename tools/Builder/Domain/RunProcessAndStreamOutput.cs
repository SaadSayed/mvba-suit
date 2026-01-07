using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace Builder.Domain
{
    public class RunProcessAndStreamOutput
    {
        private readonly string _command;
        private readonly string _arguments;
        private readonly string _workingDirectory;
        private readonly bool _writeNewlineBeforeEachErrorLine;

        public RunProcessAndStreamOutput(string command, string arguments, string workingDirectory = null, bool writeNewlineBeforeEachErrorLine = false)
        {
            _command = command;
            _arguments = arguments;
            _workingDirectory = workingDirectory;
            _writeNewlineBeforeEachErrorLine = writeNewlineBeforeEachErrorLine;
        }

        public bool RunAndGetSuccess()
        {
            var processStartInfo = new ProcessStartInfo();
            if (!(_workingDirectory is null))
            {
                Console.WriteLine("Setting WorkingDirectory to: " + _workingDirectory);
                processStartInfo.WorkingDirectory = _workingDirectory;

                if (!Directory.Exists(_workingDirectory))
                {
                    Console.Error.WriteLine($"Directory {_workingDirectory} does not exist!");
                    Environment.Exit(5);
                }

                if (_command != "cmd")
                {
                    if (!File.Exists(_command))
                    {
                        Console.Error.WriteLine($"Executable {_command} does not exist!");
                        Environment.Exit(6);
                    }
                }
            }

            processStartInfo.FileName = _command;
            processStartInfo.UseShellExecute = false; // must be false to RedirectStandardOutput per https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.processstartinfo.redirectstandardoutput?view=netframework-4.8#remarks
            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.RedirectStandardError = true;
            processStartInfo.CreateNoWindow = true;

            var process = new Process
            {
                StartInfo = processStartInfo
            };

            var terminated = new ManualResetEvent(false);
            var stdOutTerminated = new ManualResetEvent(false);
            var stdErrTerminated = new ManualResetEvent(false);


            void process_Exited(object sender, EventArgs e)
            {
                // https://stackoverflow.com/a/39624153
                Console.WriteLine("-- Received process-exited event.");
                terminated.Set();
            }

            void process_ErrorDataReceived(object sender, DataReceivedEventArgs e)
            {
                if (e.Data == null)
                {
                    Console.WriteLine("-- Received std-err-terminated event.");
                    stdOutTerminated.Set();
                    return;
                }

                if (_writeNewlineBeforeEachErrorLine)
                {
                    // write a newline first so the error message starts on a new line
                    Console.Error.WriteLine();
                }

                Console.Error.WriteLine(e.Data);
            }

            var sawNunitResultLine = false;
            var anyTestsFailed = false;
            var anyTestsHadErrors = false;
            void process_OutputDataReceived(object sender, DataReceivedEventArgs e)
            {
                if (e.Data == null)
                {
                    Console.WriteLine("-- Received std-out-terminated event.");
                    stdErrTerminated.Set();
                    return;
                }

                Console.WriteLine(e.Data);
                if (e.Data.Contains("Tests run:") && e.Data.Contains("Failures:"))
                {
                    // Console.WriteLine("-- saw NUnit result line: " + e.Data);
                    sawNunitResultLine = true;
                    // NUnit result line may look like:
                    // [14:50:31][Step 5/7] Tests run: 31, Errors: 5, Failures: 5, Inconclusive: 24, Time: 913.311496 seconds
                    // Tests run: 31, Errors: 5, Failures: 5, Inconclusive: 24, Time: 913.311496 seconds
                    var parts = e.Data.Split(',').Select(x => x.Trim()).ToList();
                    var errors = parts.First(x => x.StartsWith("Errors")).Split(':').Last().Trim();
                    anyTestsHadErrors |= errors != "0";
                    Console.WriteLine("---- Errors: " + errors + " errors? " + (errors != "0"));
                    var failures = parts.First(x => x.StartsWith("Failures")).Split(':').Last().Trim();
                    anyTestsFailed |= failures != "0";
                    Console.WriteLine("---- Failures: " + failures + " failures? " + (failures != "0"));
                }
            }

            process.Exited += process_Exited;
            process.EnableRaisingEvents = true;
            process.ErrorDataReceived += process_ErrorDataReceived;

            if (_command == "cmd")
            {
                processStartInfo.Arguments = "/c " + _arguments;
                Console.WriteLine("Executing: cmd " + processStartInfo.Arguments + (_workingDirectory is null ? "" : " from " + _workingDirectory));
            }
            else
            {
                process.OutputDataReceived += process_OutputDataReceived; // read the std output asynchronously
                processStartInfo.Arguments = _arguments;
                Console.WriteLine("Executing: " + _command + " " + processStartInfo.Arguments + (_workingDirectory is null ? "" : " from " + _workingDirectory));
            }

            try
            {
                process.Start();

                process.BeginErrorReadLine();

                if (_command == "cmd")
                {
                    // read the std output synchronously - character by character
                    int outputCharInt;
                    Console.WriteLine("-- Process standard output stream-read starting.");
                    var reader = process.StandardOutput;
                    while (!reader.EndOfStream && reader.Peek() != -1 && (outputCharInt = reader.Read()) != -1)
                    {
                        var outputChar = (char)outputCharInt;
                        Console.Write(outputChar);
                    }

                    Console.WriteLine("-- Process standard output stream-read ended.");
                    if (!process.HasExited)
                    {
                        Console.WriteLine("-- Waiting for process to exit.");
                        process.WaitForExit(TimeSpan.FromMinutes(1).Milliseconds);
                        Console.WriteLine("-- Process exited.");
                    }
                }
                else
                {
                    Console.WriteLine("-- Will handle standard output asynchronously.");
                    process.BeginOutputReadLine();
                    Console.WriteLine("-- Waiting for process to exit.");
                    WaitHandle.WaitAny(new WaitHandle[] { terminated, stdOutTerminated, stdErrTerminated }); // https://stackoverflow.com/a/73085317
                    var timeout = TimeSpan.FromSeconds(30);
                    if (!sawNunitResultLine)
                    {
                        if (!stdOutTerminated.WaitOne(timeout))
                        {
                            Console.WriteLine("-- Waited " + timeout.Seconds + " seconds for std-out-terminated signal.");
                        }

                        if (!stdErrTerminated.WaitOne(timeout))
                        {
                            Console.WriteLine("-- Waited " + timeout.Seconds + " seconds for std-err-terminated signal.");
                        }
                    }

                    if (sawNunitResultLine)
                    {
                        return !anyTestsHadErrors && !anyTestsFailed;
                    }
                }

                var processExitCode = process.ExitCode;
                Console.WriteLine("Process completed, returned exit code: " + processExitCode);
                return processExitCode == 0;
            }
            finally
            {
                process.Close();
            }
        }
    }
}
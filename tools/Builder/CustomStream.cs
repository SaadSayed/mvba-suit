using System;
using System.IO;
using System.Text;
using System.Timers;
using Builder.Tasks;

namespace Builder
{
    public class CustomStream : Stream
    {
        public const string PauseFilteringTrigger = "CustomStream: pause filtering";
        public const string ResumeFilteringTrigger = "CustomStream: resume filtering";
        private readonly TextWriter _originalStdOut;
        private static bool _filtering;
        private readonly StringBuilder _buffer = new StringBuilder();
        private readonly Timer _heartbeatTimer;
        private static readonly object _lock = new object();
        private readonly char[] _cursorChars = { '-', '/', '|', '\\' };
        private int _cursorIndex = 0;
        private bool _isFirstSpinnerCharThisLine = true;

        public CustomStream(TextWriter originalStdOut)
        {
            _originalStdOut = originalStdOut;
            _filtering = true;
            _originalStdOut.WriteLine($"{nameof(CustomStream)} - filtering is ON by default");

            // Initialize and start the heartbeat timer
            _heartbeatTimer = new Timer(1000); // 1 second
            _heartbeatTimer.Elapsed += OnHeartbeatElapsed;
            _heartbeatTimer.AutoReset = true;
            _heartbeatTimer.Enabled = true;
        }

        private void OnHeartbeatElapsed(object sender, ElapsedEventArgs e)
        {
            lock (_lock)
            {
                if (_filtering)
                {
                    if (!_isFirstSpinnerCharThisLine)
                    {
                        _originalStdOut.Write("\b"); // Move cursor back one space
                    }
                    _originalStdOut.Write(_cursorChars[_cursorIndex]);
                    _originalStdOut.Flush();
                    _isFirstSpinnerCharThisLine = false;
                    _cursorIndex = (_cursorIndex + 1) % _cursorChars.Length;
                }
            }
        }

        public static void PauseFiltering()
        {
            lock (_lock)
            {
                _filtering = false;
                Console.WriteLine($"{nameof(CustomStream)} - filtering turned OFF by {nameof(PauseFiltering)}()");
            }
        }

        public static void ResumeFiltering()
        {
            lock (_lock)
            {
                Console.WriteLine($"{nameof(CustomStream)} - filtering turned ON by {nameof(ResumeFiltering)}()");
                _filtering = true;
            }
        }

        public override void Flush()
        {
            _originalStdOut.Flush();
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotImplementedException();
        }

        public override void SetLength(long value)
        {
            throw new NotImplementedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException();
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            lock (_lock)
            {
                ClearSpinner();

                var data = Encoding.UTF8.GetString(buffer, offset, count);

                // If filtering is off, write the raw data directly and return.
                if (!_filtering)
                {
                    _originalStdOut.Write(data);
                    _originalStdOut.Flush();
                    return;
                }

                // If filtering is on, use the buffer and process lines.
                _buffer.Append(data);

                while (true)
                {
                    var str = _buffer.ToString();
                    var lineEndIndex1 = str.IndexOf('\n');
                    var lineEndIndex2 = str.IndexOf('\r');

                    if (lineEndIndex1 == -1 && lineEndIndex2 == -1)
                    {
                        // No newline found, so we break and wait for more data.
                        break;
                    }

                    var endIndex = lineEndIndex1 != -1 ? lineEndIndex1 : lineEndIndex2;
                    var line = _buffer.ToString(0, endIndex);
                    _buffer.Remove(0, endIndex + 1);

                    _isFirstSpinnerCharThisLine = true;
                    WriteBufferedOutput(line);
                }
            }
        }

        private void WriteBufferedOutput(string line)
        {
            if (line.Contains(PauseFilteringTrigger))
            {
                _originalStdOut.WriteLine($"{nameof(CustomStream)} - filtering turned OFF by: " + line);
                _filtering = false;
            }
            else if (line.Contains(ResumeFilteringTrigger))
            {
                _originalStdOut.WriteLine($"{nameof(CustomStream)} - filtering turned ON by: " + line);
                _filtering = true;
            }
            // This handles cases where the buffer is processed after filtering is turned off.
            else if (!_filtering)
            {
                _originalStdOut.WriteLine(line);
            }
            else if (line.StartsWith(TaskHandler.TASK_PREFIX + " Running"))
            {
                if (Position > 0)
                {
                    _originalStdOut.WriteLine();
                    Position = 0;
                }

                _originalStdOut.WriteLine(line.Substring(TaskHandler.TASK_PREFIX.Length));
            }
            else if (line.Contains(": warning MSB") || // compile warning
                     line.Contains(": error CS") || // compile error
                     line.Contains("Tests run:") ||
                     (line.Contains("Test") && line.Contains("passed") && line.Contains("skipped")) || // react test report
                     (line.Contains("script:") && line.Contains("finished"))) // sql db update script
            {
                if (Position > 0)
                {
                    _originalStdOut.WriteLine();
                    Position = 0;
                }

                _originalStdOut.WriteLine(line);
            }
            else
            {
                // This is the filtering path, so we don't write anything here.
                Position++;
            }
        }

        private void ClearSpinner()
        {
            _originalStdOut.Write("\b \b");
            _isFirstSpinnerCharThisLine = true;
            _originalStdOut.Flush();
        }

        public override void Close()
        {
            lock (_lock)
            {
                // Stop the timer
                _heartbeatTimer.Stop();
                _heartbeatTimer.Dispose();

                ClearSpinner();

                // Write any remaining data from the buffer directly.
                var remaining = _buffer.ToString();
                if (!string.IsNullOrEmpty(remaining))
                {
                    _originalStdOut.Write(remaining);
                }
                _buffer.Clear(); // Use Clear() for StringBuilder
            }
            base.Close();
        }

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotImplementedException();
        public override long Position { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using Builder.Tasks;

namespace Builder.Domain
{
    public static class DeployTools
    {
        public static void DeployApp(string working_dir, string zip_file, string env)
        {
            if (!Directory.Exists(working_dir))
            {
                Directory.CreateDirectory(working_dir);
            }
            else
            {
                TaskHandler.SafeDeleteDirectory(Path.Combine(working_dir, "bin"));
                TaskHandler.SafeDeleteDirectory(Path.Combine(working_dir, "Content"));
                TaskHandler.SafeDeleteDirectory(Path.Combine(working_dir, "DatabaseScripts"));
                TaskHandler.SafeDeleteDirectory(Path.Combine(working_dir, "Views"));
            }

            // unzip the files to working directory
            TaskHandler.Unzip(zip_file, working_dir);

            Console.WriteLine($"environment is {env}");

            var configFiles = Directory.GetFiles(working_dir, "*.config*");

            Console.WriteLine($"found {configFiles.Length} .config files in {working_dir}");
            foreach (var file in configFiles)
            {
                Console.WriteLine($"\t{file}");
            }

            while (Directory.GetFiles(working_dir, $"*.config.{env}").Length > 0)
            {
                var configWithEnv = Directory.GetFiles(working_dir, $"*.config.{env}").First();
                var config = Path.GetFileName(configWithEnv).Replace($".{env}", "");
                if (File.Exists(Path.Combine(working_dir, config)))
                {
                    Console.WriteLine($"deleting {Path.Combine(working_dir, config)}");
                    File.Delete(Path.Combine(working_dir, config));
                }
                Console.WriteLine($"renaming {Path.Combine(working_dir, configWithEnv)} to {Path.Combine(working_dir, config)}");
                File.Move(Path.Combine(working_dir, configWithEnv), Path.Combine(working_dir, config));
            }
        }

        public static void StopService(string serviceName)
        {
            if (!ServiceExists(serviceName))
            {
                Console.Error.WriteLine($"Cannot stop service {serviceName} - does not exist.");
                return;
            }
            Console.WriteLine("\tstopping service "+serviceName);
            var serviceController = new ServiceController(serviceName);
            if (!serviceController.CanStop)
            {
                return;
            }
            serviceController.Stop();
            serviceController.WaitForStatus(ServiceControllerStatus.Stopped);
        }

        private static bool ServiceExists(string serviceName)
        {
            var services = new List<ServiceController>();
            services.AddRange(ServiceController.GetServices());
            services.Add(new ServiceController("w3svc"));

            foreach (var service in services)
            {
                if (service.ServiceName.Equals(serviceName))
                {
                    return true;
                }
            }
            return false;
        }

        public static void StartService(string serviceName)
        {
            if (!ServiceExists(serviceName))
            {
                Console.Error.WriteLine($"Cannot start service {serviceName} - does not exist.");
                return;
            }
            Console.WriteLine("\tstarting service " + serviceName);

            using (var serviceController = new ServiceController(serviceName))
            {
                try
                {
                    // Check if the service is already running
                    if (serviceController.Status == ServiceControllerStatus.Running)
                    {
                        Console.WriteLine($"{serviceName} is already running.");
                        return;
                    }

                    var timeout = TimeSpan.FromMilliseconds(TimeSpan.FromSeconds(30).Milliseconds);

                    Console.WriteLine($"Attempting to start {serviceName}...");
                    serviceController.Start();

                    // Wait for the service to enter the Running state
                    serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);

                    Console.WriteLine($"{serviceName} is now running.");
                }
                catch (InvalidOperationException ex)
                {
                    // This is often thrown if the service is not installed or permissions are insufficient
                    Console.WriteLine($"Error starting {serviceName}: {ex.Message}");
                    Console.WriteLine("Ensure you are running the application with Administrator privileges.");
                }
                catch (System.ServiceProcess.TimeoutException)
                {
                    Console.WriteLine($"Timeout expired while waiting for {serviceName} to start.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }
            }
        }
    }
}
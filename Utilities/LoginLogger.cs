namespace PaymentGatewaySystem.Utilities
{
    // Writes application events (login, registration, payment) to a text file.
    public class LoginLogger
    {
        private string logFilePath;

        public string LogFilePath
        {
            get { return logFilePath; }
            set { logFilePath = value; }
        }

        public LoginLogger()
        {
            string projectFolder = Directory.GetCurrentDirectory();

            // Supports running from either the project or its parent folder.
            if (Directory.Exists(Path.Combine(projectFolder, "PaymentGatewaySystem")))
            {
                projectFolder = Path.Combine(projectFolder, "PaymentGatewaySystem");
            }

            LogFilePath = Path.Combine(projectFolder, "Logs", "AppLog.txt");
        }

        public void WriteLog(string eventType, string details)
        {
            try
            {
                string logFolder = Path.GetDirectoryName(LogFilePath);
                Directory.CreateDirectory(logFolder);

                // true appends new records instead of replacing the file.
                using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                {
                    writer.WriteLine("----------------------------------------");
                    writer.WriteLine("Date and Time: " + DateTime.Now);
                    writer.WriteLine("Event: " + eventType);
                    writer.WriteLine(details);
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine("Could not write the log: " + exception.Message);
            }
        }

        public void WriteLoginAttempt(string username, string status, int attemptCount)
        {
            string details = "Username: " + username + Environment.NewLine +
                "Entered Password: [REDACTED]" + Environment.NewLine +
                "Status: " + status + Environment.NewLine +
                "Failed Attempts: " + attemptCount;

            WriteLog("LOGIN", details);
        }

        public void WriteRegistration(string username, bool success)
        {
            string status = success ? "SUCCESS" : "USERNAME ALREADY EXISTS";
            string details = "Username: " + username + Environment.NewLine +
                "Status: " + status;

            WriteLog("REGISTRATION", details);
        }

        public void WritePayment(string sender, string receiver, double amount,
            string currency, double convertedAmount, string paymentType)
        {
            string details = "Sender: " + sender + Environment.NewLine +
                "Receiver: " + receiver + Environment.NewLine +
                "Amount: " + amount + " " + currency + Environment.NewLine +
                "Converted Amount (INR): " + convertedAmount + Environment.NewLine +
                "Payment Type: " + paymentType;

            WriteLog("PAYMENT", details);
        }
    }
}

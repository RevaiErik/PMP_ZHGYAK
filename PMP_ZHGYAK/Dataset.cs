using System;
using System.Collections.Generic;
using System.IO;

namespace PMP_ZHGYAK
{
    public class Dataset
    {
        private List<User> users = new List<User>();

        public int Count => users.Count;

        public Dataset(string filename)
        {
           
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string path = Path.Combine(projectRoot, "PMP_ZHGYAK", "src", filename);

            using (var sr = new StreamReader(path, System.Text.Encoding.UTF8))
            {
                sr.ReadLine();
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        users.Add(new User(line));
                }
            }
        }

        public double AverageMonthlyRevenue(SubscriptionType type)
        {
            int sum = 0, cnt = 0;
            foreach (var u in users)
            {
                if (u.SubscriptionType == type)
                {
                    sum += u.Fee;
                    cnt++;
                }
            }
            return cnt == 0 ? 0 : (double)sum / cnt;
        }

        public User[] CollectNonPayers(int days)
        {
            List<User> result = new List<User>();
            foreach (var u in users)
            {
                if (u.DaysSinceLastPayment() >= days)
                    result.Add(u);
            }
            return result.ToArray();
        }

        public string MaximalAgeData()
        {
            if (users.Count == 0) return "";
            int maxAge = users[0].Age;
            int idx = 0;
            for (int i = 1; i < users.Count; i++)
            {
                if (users[i].Age > maxAge)
                {
                    maxAge = users[i].Age;
                    idx = i;
                }
            }
            return users[idx].DataAsText();
        }

        public string DistributionOfDeviceType(DeviceType deviceType)
        {
            Dictionary<CountryName, int> countryCounts = new Dictionary<CountryName, int>();
            int total = 0;
            foreach (CountryName c in Enum.GetValues(typeof(CountryName)))
                countryCounts[c] = 0;

            foreach (var u in users)
            {
                if (u.DeviceType == deviceType)
                {
                    countryCounts[u.Country]++;
                    total++;
                }
            }

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"-- Distribution of {deviceType} --");
            foreach (CountryName c in Enum.GetValues(typeof(CountryName)))
            {
                double percent = total == 0 ? 0 : (double)countryCounts[c] * 100 / total;
                sb.AppendLine($"{c}: {percent:F2}%");
            }
            return sb.ToString();
        }
    }
}

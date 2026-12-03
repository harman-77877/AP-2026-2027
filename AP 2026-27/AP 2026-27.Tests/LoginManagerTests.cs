using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AP_2026_27;

namespace LoginSecurityMonitor.Tests

{
    [TestClass]
    public class LoginManagerTests
    {
        private LoginAttempts MakeAttempt(string username, string ip, string result, string time)
        {
            return new LoginAttempts(username, "2026-11-10T" + time + ":00", ip, result);

        }

        private List<LoginAttempts> MakeSampleData()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            data.Add(MakeAttempt("charlie", "172.16.0.5", "FAILED", "09:30"));
            data.Add(MakeAttempt("alice", "192.168.1.10", "SUCCESS", "09:10"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:20"));
            data.Add(MakeAttempt("Alice", "192.168.1.10", "SUCCESS", "09:05"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:25"));
            return data;
        }

        //========================= FileManager Tests ==========================//

        [TestMethod]
        public void IsValidIpAddress_ValidAddress_ReturnsTrue()
        {
            Assert.IsTrue(FileManager.IsValidIpAddress("192.168.1.10"));
        }

        [TestMethod]
        public void IsValidIpAddress_NumberAbove255_RetunrsFalse()
        {
            Assert.IsFalse(FileManager.IsValidIpAddress("300.1.1.1"));
        }

        [TestMethod]
        public void IsValidIpAddress_OnlyThreeParts_ReturnsFalse()
        {
            Assert.IsFalse(FileManager.IsValidIpAddress("192.168.1"));

        }

        [TestMethod]
        public void CheckAttempt_ValidRecord_ReturnsNoProblem()
        {
            LoginAttempts attempt = MakeAttempt("alice", "192.168.1.10", "SUCCESS", "08:00");

            string problem = FileManager.CheckAttempt(attempt);

            Assert.AreEqual("", problem);
        }

        [TestMethod]
        public void CheckAttempt_MissingUsername_ReturnsProblem()
        {
            LoginAttempts attempt = new LoginAttempts("bob", "not a date", "10.0.0.15", "FAILED");

            string problem = FileManager.CheckAttempt(attempt);

            Assert.AreNotEqual("", problem);
        }

        [TestMethod]
        public void  LoadFromJson_MissingFile_ThrowsFileNotFoundException()
        {
            FileManager fileManager = new FileManager();
            bool errorThrown = false;

            try
            {
                fileManager.LoadFromJson<LoginAttempts>("this_file_does_not_exist.json");
            }
            catch (FileNotFoundException)
            {
                errorThrown = true;
            }

            Assert.IsTrue(errorThrown);
        }

        [TestMethod]
        public void LoadFromJson_MalformedJson_ThrowsJsonException()
        {
            File.WriteAllText("test_malformed.json", "[ { \"Username\": \"bob\" \"Result\": \"FAILED\" ");
            FileManager fileManager = new FileManager();
            bool errorThrown = false;

            try
            {
                fileManager.LoadFromJson<LoginAttempts>("test_malformed.json");
            }
            catch (JsonException)
            {
                errorThrown = true;
            }

            Assert.IsTrue(errorThrown);
        }

        [TestMethod]
        public void LoadLoginAttempts_SomeInvalidRecords_KeepsValidAndSkipsInvalid()
        {
            string json =
                 "[" +
                "{\"Username\":\"alice\",\"Timestamp\":\"2026-11-10T08:00:00\",\"IpAddress\":\"192.168.1.10\",\"Result\":\"SUCCESS\"}," +
                "{\"Username\":\"bob\",\"Timestamp\":\"2026-11-10T08:05:00\",\"IpAddress\":\"999.1.1.1\",\"Result\":\"FAILED\"}," +
                "{\"Username\":\"carl\",\"Timestamp\":\"2026-11-10T08:10:00\",\"IpAddress\":\"10.0.0.1\"}" +
                "]";

            File.WriteAllText("test_mixed.json", json);
            FileManager fileManager = new FileManager();

            List<LoginAttempts> attempts = fileManager.LoadLoginAttempts("test_mixed.json");

            Assert.AreEqual(1, attempts.Count);
            Assert.AreEqual(2, fileManager.Warnings.Count);
        }

        //==========================SearchManager Tests============================//

        [TestMethod]
        public void SearchByUsername_DifferentCapitals_FindsAllMatches()
        {
            List<LoginAttempts> data = MakeSampleData();

            List<LoginAttempts> results = SearchManager.SearchByUsername(data, "ALICE");

            Assert.AreEqual(2, results.Count);
        }

        [TestMethod]
        public void SearchByIpAddress_ExistingIp_FindsAllMatches()
        {
            List<LoginAttempts> data = MakeSampleData();

            List<LoginAttempts> results = SearchManager.SearchByIpAddress(data, "10.0.0.15");

            Assert.AreEqual(2, results.Count);
        }

        [TestMethod]
        public void SearchByIpAddress_NoMatch_RetunrsEmptyList()

        {
            List<LoginAttempts> data = MakeSampleData();

            List<LoginAttempts> results = SearchManager.SearchByIpAddress(data, "8.8.8.8");

            Assert.AreEqual(0, results.Count);
        }

        //==========================SortManager Test===========================//

        [TestMethod]
        public void SortByDate_UnsortedData_OldestFirst()
        {
            List<LoginAttempts> data = MakeSampleData();

            SortManager.SortByDate(data);

            Assert.AreEqual("Alice", data[0].Username);
            Assert.AreEqual("alice", data[1].Username);
            Assert.AreEqual("charlie", data[4].Username);

        }

        [TestMethod]
        public void SortByUsername_UnsortedData_AlphabeticalOrder()
        {
            List<LoginAttempts> data = MakeSampleData();

            SortManager.SortByUsername(data);

            Assert.AreEqual("alice", data[0].Username.ToLower());
            Assert.AreEqual("alice", data[1].Username.ToLower());
            Assert.AreEqual("bob", data[2].Username);
            Assert.AreEqual("bob", data[3].Username);
            Assert.AreEqual("charlie", data[4].Username);
        }

        [TestMethod]
        public void SortUsersByFailures_PutsMotsFailuresFirst()
        {
            Dictionary<string, int> failedCounts = new Dictionary<string, int>();
            failedCounts["car"] = 1;
            failedCounts["bob"] = 3;
            failedCounts["amy"] = 0;

            List<string> usernames = new List<string>();
            usernames.Add("carl");
            usernames.Add("bob");
            usernames.Add("amy");

            SortManager.SortUserByFailures(usernames, failedCounts);

            Assert.AreEqual("bob", usernames[0]);
            Assert.AreEqual("carl", usernames[1]);
            Assert.AreEqual("amy", usernames[2]);
        }

        //==========================Rule Tests===========================//

        [TestMethod]
        public void RepeateddFailuresRule_ThreeFailures_RaisesAlert()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:01"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:02"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:03"));
            RepeatedFailuresRules rule = new RepeatedFailuresRules(3);

            List<SecurityAlerts> alerts = rule.Evaluate(data);

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual("User 'bob'", alerts[0].Subject);

        }

        [TestMethod]
        public void RepeatedFailuresRule_TwoFailures_NoAlert()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:02"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:02"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "SUCCESS", "09:03"));
            RepeatedFailuresRules rule = new RepeatedFailuresRules(3);

            List<SecurityAlerts> alerts = rule.Evaluate(data);

            Assert.AreEqual(0, alerts.Count);

        }

        [TestMethod]
        public void SuccessAfterFailuresRule_SuccessAfterThreeFailures_RaisesHighAlert()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            data.Add(MakeAttempt("bob", "10.0.0.15", "SUCCESS", "09:04"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:01"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:02"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:03"));
            SuccessAfterFailuresRule rule = new SuccessAfterFailuresRule(3);

            List<SecurityAlerts> alerts = rule.Evaluate(data);

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual("High", alerts[0].Severity);
        }

        [TestMethod]

        public void HighVolumeIpRule_ElevenAttempts_RaieseAlert()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            for (int i = 0; i < 11; i++) 
            {
                data.Add(MakeAttempt("user" + i, "203.0.113.50", "FAILED", "10:00"));
            }
            HighVolumeIpRule rule = new HighVolumeIpRule(10);

            List<SecurityAlerts> alerts = rule.Evaluate(data);

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual("IP 203.0.113.50", alerts[0].Subject);
        }

        [TestMethod]
        public void HighVolumeIpRule_TenAttempts_NoAlert()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            for (int i = 0; i < 10; i++)
            {
                data.Add(MakeAttempt("user" + i, "203.0.113.50", "FAILED", "10:00"));
            }
            HighVolumeIpRule rule = new HighVolumeIpRule(10);

            List<SecurityAlerts> alerts = rule.Evaluate(data);

            Assert.AreEqual(0,alerts.Count);
        }

        //==========================SecurityAnalyzer Tests============================//

        [TestMethod]
        public void CreateRule_KnownType_ReturnsCorrectRule()
        {
            ISecurityRules rule = SecurityAnalyzers.CreateRule("SuccessAfterFailures");

            Assert.AreEqual("Success After Failed Logins", rule.GetName());
        }

        [TestMethod]
        public void Analyse_ThreeFailuresThenSuccess_FindsTwoAlerts()
        {
            List<LoginAttempts> data = new List<LoginAttempts>();
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:01"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:02"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "FAILED", "09:03"));
            data.Add(MakeAttempt("bob", "10.0.0.15", "SUCCESS", "09:04"));
            SecurityAnalyzers analyzer = new SecurityAnalyzers();

            List<SecurityAlerts> alerts = analyzer.Analyse(data);

            Assert.AreEqual(2, alerts.Count);

        }


    }
}
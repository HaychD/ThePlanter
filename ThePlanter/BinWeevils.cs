using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

namespace ThePlanter
{
    public static class BinWeevils
    {

        #region BwHeaders
        public static class Headers
        {
            public static CookieContainer LoginCookie = new CookieContainer();
            public static string User_Agent = @"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/80.0.3987.116 Safari/537.36 OPR/67.0.3575.130";
            public static string X_Requested_With = "ShockwaveFlash/32.0.0.371";
            public static string Content_Type = "application/x-www-form-urlencoded";
            public static string Play_Referer = "https://play.binweevils.com/game.php";
            public static string Lb_Referer = "https://play.binweevils.com/[[IMPORT]]/cdn.binw.net/core390.swf";
            public static string Play_Host = "play.binweevils.com";
            public static string Lb_Host = "lb.binweevils.com";
            public static string Play_Origin = null;
            public static string Lb_Origin = "https://play.binweevils.com";
        }

        private static BinWeevilsWebClient BinWeevilsWebClient(bool play = true, bool post = true)
        {
            using(BinWeevilsWebClient c = new ThePlanter.BinWeevilsWebClient())
            {
                c.Headers[HttpRequestHeader.UserAgent] = Headers.User_Agent;
                c.Cookies = Headers.LoginCookie;

                if(post)
                {
                    c.Headers[HttpRequestHeader.ContentType] = Headers.Content_Type;
                }
                
                if(play)
                {
                    c.Headers[HttpRequestHeader.Referer] = Headers.Play_Referer;
                    c.Headers.Add("Origin", Headers.Play_Origin);
                }
                else
                {
                    c.Headers[HttpRequestHeader.Referer] = Headers.Lb_Referer;
                    c.Headers[HttpRequestHeader.Host] = Headers.Lb_Host;
                    c.Headers.Add("Origin", Headers.Lb_Origin);
                    c.Headers.Add("X-Requested-With", Headers.X_Requested_With);
                }

                return c;
            }
        }
        #endregion

        #region WeevilInfo
        public static class Weevil
        {
            public static bool LoggedIn = false;
            public static string UserName = "";
            public static string Password = "";
            public static int Idx = 0;
            public static bool Tycoon = false;
            public static int Mulch = 0;
            public static int Dosh = 0;
            public static int Level = 0;
            public static int Xp = 0;
            public static int Xp1 = 0;
            public static int Xp2 = 0;
            public static bool Activated = false;
            public static bool CanSpeak = false;
            public static int Food = 0;
            public static List<string> WitheredPlantIds = new List<string>();
            public static List<string> UnWitheredPlantIds = new List<string>();
            public static List<string> InboxPlantIds = new List<string>();
            public static List<string> FailedIds = new List<string>();
        }

        public static string ToReadableString(string val)
        {
            return string.Format("{0:n0}", Convert.ToInt64(val));
        }

        private static int getGrowTime(int _growTime)
        {
            return _growTime * 250 / (150 + 100);
        }

        private static int getCycleTime(int _cycleTime)
        {
            return _cycleTime * 150 / (50 + 100);
        }

        public static string PlantStatePerishable(int age, int growTime, int cycleTime)
        {
            int perishTime = growTime + cycleTime - 2;
            if (age < getGrowTime(growTime))
                return $"GROWING {(100 * age / getGrowTime(growTime)).ToString()}% DONE";
            else if (age >= getGrowTime(growTime) && age < perishTime * 0.8)
                return "HARVESTABLE";
            else if (age >= perishTime * 0.8 && age < perishTime)
                return "NEARLY PERISHED";
            else
                return "PERISHED";
        }

        public static string PlantStateNonPerishable(int age, int growTime, int cycleTime)
        {
            if (age < getGrowTime(growTime))
                return $"GROWING {(100 * age / getGrowTime(growTime)).ToString()}% DONE";
            else if (age >= getGrowTime(growTime) && age < getGrowTime(growTime) + getCycleTime(cycleTime))
                return $"FRUITING {(100 * (age - getGrowTime(growTime)) / getCycleTime(cycleTime)).ToString()}% DONE";
            else
                return "HARVESTABLE";
        }
        #endregion

        #region ApiCalls
        public class PHPCall
        {
            private bool APIServer = false;
            private string Path = "";

            public PHPCall(string param1, bool param2 = false) { APIServer = param2; SetPath(param1); }

            private void SetPath(string param1)
            {
                if (APIServer)
                    Path = "https://" + Headers.Lb_Host + "/" + param1 + "?rndVar=" + Math.Random();
                else
                    Path = "https://" + Headers.Lb_Host + "/php/" + param1 + ".php?rndVar=" + Math.Random();
            }

            public async Task FireAndForget(List<string> param1, List<string> param2, bool param3 = false, bool param4 = true)
            {
                NameValueCollection variables = new NameValueCollection();
                int var_20 = 0;
                string var_11 = null;
                List<string> var_5 = new List<string>(param1);
                List<string> var_6 = new List<string>(param2);
                bool var_7 = param3;

                if(var_7)
                {
                    var_20 = Math.GetTimer();
                    var_5.Add("st");
                    var_6.Add(var_20.ToString());
                    var_11 = Rssmv.o_2(var_6);
                    var_5.Add("hash");
                    var_6.Add(var_11);
                }

                int i = var_5.ToList().Count - 1;

                while(i >= 0)
                {
                    variables.Add(var_5.ToList()[i], var_6.ToList()[i]);
                    i--;
                }

                using(ThePlanter.BinWeevilsWebClient c = BinWeevilsWebClient(false, param4))
                {
                    byte[] final = (param4 ? await c.UploadValuesTaskAsync(Path, "POST", variables) : Encoding.UTF8.GetBytes(await c.DownloadStringTaskAsync(Path)));
                    Headers.LoginCookie.Add(c.ResponseCookies);
                }

            }

            public async Task<string> SendAndAwaitResponse(List<string> param1, List<string> param2, bool param3 = false, bool param4 = true)
            {
                NameValueCollection variables = new NameValueCollection();
                int var_20 = 0;
                string var_11 = null;
                List<string> var_5 = new List<string>(param1);
                List<string> var_6 = new List<string>(param2);
                bool var_7 = param3;

                if (var_7)
                {
                    var_20 = Math.GetTimer();
                    var_5.Add("st");
                    var_6.Add(var_20.ToString());
                    var_11 = Rssmv.o_2(var_6);
                    var_5.Add("hash");
                    var_6.Add(var_11);
                }

                int i = var_5.ToList().Count - 1;

                while (i >= 0)
                {
                    variables.Add(var_5.ToList()[i], var_6.ToList()[i]);
                    i--;
                }

                using (ThePlanter.BinWeevilsWebClient c = BinWeevilsWebClient(false, param4))
                {
                    byte[] final = (param4 ? await c.UploadValuesTaskAsync(Path, "POST", variables) : Encoding.UTF8.GetBytes(await c.DownloadStringTaskAsync(Path)));
                    Headers.LoginCookie.Add(c.ResponseCookies);
                    return Encoding.UTF8.GetString(final);
                }
            }
        }

        public class PHP2Call
        {
            private string Path = "";

            public PHP2Call(string param1) { Path = "https://" + Headers.Lb_Host + "/php2/" + param1 + ".php?rndVar=" + Math.Random(); }

            public async Task FireAndForget(List<string> param1, List<string> param2, bool param3 = false, bool param4 = true)
            {
                NameValueCollection variables = new NameValueCollection();
                List<string> var_5 = new List<string>(param1);
                List<string> var_6 = new List<string>(param2);

                int i = var_5.ToList().Count - 1;

                while (i >= 0)
                {
                    variables.Add(var_5.ToList()[i], var_6.ToList()[i]);
                    i--;
                }

                using (ThePlanter.BinWeevilsWebClient c = BinWeevilsWebClient(false, param4))
                {
                    byte[] final = (param4 ? await c.UploadValuesTaskAsync(Path, "POST", variables) : Encoding.UTF8.GetBytes(await c.DownloadStringTaskAsync(Path)));
                    Headers.LoginCookie.Add(c.ResponseCookies);
                }
            }

            public async Task<string> SendAndAwaitResponse(List<string> param1, List<string> param2, bool param3 = false, bool param4 = true)
            {
                NameValueCollection variables = new NameValueCollection();
                List<string> var_5 = new List<string>(param1);
                List<string> var_6 = new List<string>(param2);

                int i = var_5.ToList().Count - 1;

                while (i >= 0)
                {
                    variables.Add(var_5.ToList()[i], var_6.ToList()[i]);
                    i--;
                }

                using (ThePlanter.BinWeevilsWebClient c = BinWeevilsWebClient(false, param4))
                {
                    byte[] final = (param4 ? await c.UploadValuesTaskAsync(Path, "POST", variables) : Encoding.UTF8.GetBytes(await c.DownloadStringTaskAsync(Path)));
                    Headers.LoginCookie.Add(c.ResponseCookies);
                    return Encoding.UTF8.GetString(final);
                }
            }
        }
        #endregion

        #region Login
        public static async Task<bool> Login(string username, string password)
        {
            try
            {
                using(ThePlanter.BinWeevilsWebClient c = BinWeevilsWebClient())
                {
                    byte[] final = await c.UploadDataTaskAsync("https://www.binweevils.com/login", "POST", Encoding.UTF8.GetBytes($"userID={username}&password={password}"));
                    Headers.LoginCookie.Add(c.ResponseCookies);
                    if (Encoding.UTF8.GetString(final).Contains("register.php"))
                        return false;
                    else
                        return true;
                }
            }
            catch(Exception) { return false; }
        }

        private static string GetTick() // this isnt really needed
        {
            try
            {
                using(ThePlanter.BinWeevilsWebClient c = BinWeevilsWebClient(true, false))
                {
                    byte[] final = c.UploadData("https://play.binweevils.com/stats/tick", "POST", Encoding.UTF8.GetBytes(""));
                    Headers.LoginCookie.Add(c.ResponseCookies);
                    return Encoding.UTF8.GetString(final);
                }
            }
            catch(Exception) { return null; }
        }
        #endregion

        #region Responses

        public delegate void UpdatePlantsUnWitheredText(string amtunwithered);
        public delegate void UpdatePlantsPlantedText(string amtplanted);
        public delegate void UpdateWeevilStats();
        public delegate void UpdateWeevilIdxTyc();
        public delegate void UpdateWordSearchNewMulchAndXp(string mulch, string xp);

        public static async Task GetLoginDetailsAsync(UpdateWeevilIdxTyc updateWeevilIdxTyc)
        {
            try
            {
                BinWeevils.PHP2Call Php2Call = new BinWeevils.PHP2Call("weevil/get-login-details");
                string response = await Php2Call.SendAndAwaitResponse(new List<string>(), new List<string>(), false, false);
                foreach (string vars in response.Split('&'))
                {
                    if (vars.Contains("userIDX"))
                        BinWeevils.Weevil.Idx = Convert.ToInt32(vars.Replace("userIDX=", ""));
                    else if (vars.Contains("tycoon"))
                        BinWeevils.Weevil.Tycoon = vars.Replace("tycoon=", "") == "1";
                }
                updateWeevilIdxTyc();
            }
            catch (Exception x) { MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static async void GetWeevilStatsAsync(UpdateWeevilStats updateWeevilInfo)
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("nest/get-weevil-stats", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>() { "idx", "key" }, new List<string>() { BinWeevils.Weevil.Idx.ToString(), "0" }, true);
                foreach (string vars in response.Split('&'))
                {
                    if (vars.Contains("level"))
                        BinWeevils.Weevil.Level = Convert.ToInt32(vars.Replace("level=", ""));
                    else if (vars.Contains("mulch"))
                        BinWeevils.Weevil.Mulch = Convert.ToInt32(vars.Replace("mulch=", ""));
                    else if (vars.Contains("dosh"))
                        BinWeevils.Weevil.Dosh = Convert.ToInt32(vars.Replace("dosh=", ""));
                    else if (vars.Contains("xp="))
                        BinWeevils.Weevil.Xp = Convert.ToInt32(vars.Replace("xp=", ""));
                    else if (vars.Contains("xp1"))
                        BinWeevils.Weevil.Xp1 = Convert.ToInt32(vars.Replace("xp1=", ""));
                    else if (vars.Contains("xp2"))
                        BinWeevils.Weevil.Xp2 = Convert.ToInt32(vars.Replace("xp2=", ""));
                    else if (vars.Contains("activated"))
                        BinWeevils.Weevil.Activated = vars.Replace("activated=", "") == "1";
                    else if (vars.Contains("cs="))
                        BinWeevils.Weevil.CanSpeak = vars.Replace("cs=", "") == "0";
                    else if (vars.Contains("food"))
                        BinWeevils.Weevil.Food = Convert.ToInt32(vars.Replace("food=", ""));
                }
                updateWeevilInfo();
            }
            catch (Exception x) { MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static async Task<int> HarvestUnWitheredPlantsAsync(UpdatePlantsUnWitheredText updatePlantsUnWitheredText)
        {
            try
            {
                int harvested = 0;
                List<Task<int>> tasks = new List<Task<int>>();

                foreach (string plantids in BinWeevils.Weevil.UnWitheredPlantIds)
                {
                    tasks.Add(HarvestUnWitheredPlantsAsyncP(plantids, updatePlantsUnWitheredText));
                }

                await Task.WhenAll(tasks);

                foreach (var ran in tasks)
                {
                    if (ran.Result == 1)
                        harvested++;
                }

                return harvested;
            }
            catch(Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private static async Task<int> HarvestUnWitheredPlantsAsyncP(string PlantId, UpdatePlantsUnWitheredText updatePlantsUnWitheredText)
        {
            try
            {
                int amtwithered = BinWeevils.Weevil.UnWitheredPlantIds.Count;
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/harvest-plant", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>() { "plantID" }, new List<string>() { PlantId });

                for (int i = 0; i < BinWeevils.Weevil.UnWitheredPlantIds.Count; i++)
                    if (response.Contains(BinWeevils.Weevil.UnWitheredPlantIds[i]))
                    {
                        amtwithered--;
                        updatePlantsUnWitheredText(amtwithered.ToString());
                        return 1;
                    }

                if (response.Contains(PlantId))
                {
                    updatePlantsUnWitheredText(amtwithered.ToString());
                    return 1;
                }
                else
                    return 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static async Task<int> HarvestPlantsAsync(object[] Items, UpdatePlantsUnWitheredText updatePlantsUnWitheredText)
        {
            try
            {
                int harvested = 0;
                List<Task<int>> tasks = new List<Task<int>>();

                foreach(string plantids in Items)
                {
                    if (plantids.Contains("HARVESTABLE"))
                        tasks.Add(HarvestPlantsAsyncP(plantids.Split('|')[0].Split(':')[1].Replace(" ", ""), updatePlantsUnWitheredText));
                }

                await Task.WhenAll(tasks);

                foreach (var ran in tasks)
                {
                    if (ran.Result == 1)
                        harvested++;
                }

                return harvested;
            }
            catch(Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private static async Task<int> HarvestPlantsAsyncP(string PlantId, UpdatePlantsUnWitheredText updatePlantsUnWitheredText)
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/harvest-plant", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>() { "plantID" }, new List<string>() { PlantId });

                if (response.Contains(PlantId))
                {
                    try
                    {
                        foreach(string ids in BinWeevils.Weevil.UnWitheredPlantIds)
                            if(PlantId == ids || PlantId.Contains(ids))
                            {
                                BinWeevils.Weevil.UnWitheredPlantIds.Remove(ids);
                                updatePlantsUnWitheredText(BinWeevils.Weevil.UnWitheredPlantIds.Count.ToString());
                            }
                    }
                    catch(Exception) { } // dont need to put anything
                    return 1;
                }
                else
                    return 0;
            }
            catch(Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static async Task<string> GetPlantConfigsAsync()
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/get-plant-configs", true);
                return await PhpCall.SendAndAwaitResponse(new List<string>() { "userID" }, new List<string>() { BinWeevils.Weevil.UserName });
            }
            catch(Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static async Task<string> GetPlantInboxAsync()
        {
            try
            {
                BinWeevils.PHP2Call Php2Call = new BinWeevils.PHP2Call("nest/getStoredGardenItemsAndSeeds");
                return await Php2Call.SendAndAwaitResponse(new List<string>() { "idx" }, new List<string>() { BinWeevils.Weevil.Idx.ToString() });
            }
            catch (Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static async Task PlantSeedsAsync(int AmtPlanted, UpdatePlantsPlantedText updatePlantsPlantedText)
        {
            try
            {
                List<Task> tasks = new List<Task>();

                foreach(string plantids in BinWeevils.Weevil.InboxPlantIds)
                {
                    tasks.Add(PlantSeedsAsyncP(AmtPlanted, plantids, updatePlantsPlantedText));
                }

                await Task.WhenAll(tasks);
            }
            catch (Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static async Task PlantSeedsAsyncP(int AmtPlanted, string PlantId, UpdatePlantsPlantedText updatePlantsPlantedText)
        {
            try
            {
                int amtplanted = AmtPlanted;
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/add-plant", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>() { "plantID", "x", "z" }, new List<string>() { PlantId, "1", "1".ToString() }, true);

                if (response.Contains("res=0"))
                {
                    amtplanted++;
                    updatePlantsPlantedText(amtplanted.ToString());
                }
                else
                    BinWeevils.Weevil.FailedIds.Add(PlantId);
            }
            catch(Exception)
            { BinWeevils.Weevil.FailedIds.Add(PlantId); } // dont need to put anything
        }

        public static async Task PlantFailedSeedsAsync(int AmtPlanted, UpdatePlantsPlantedText updatePlantsPlantedText)
        {
            try
            {
                List<Task> tasks = new List<Task>();

                foreach (string plantids in BinWeevils.Weevil.FailedIds)
                {
                    tasks.Add(PlantFailedSeedsAsyncP(AmtPlanted, plantids, updatePlantsPlantedText));
                }

                await Task.WhenAll(tasks);
            }
            catch (Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static async Task PlantFailedSeedsAsyncP(int AmtPlanted, string PlantId, UpdatePlantsPlantedText updatePlantsPlantedText)
        {
            try
            {
                int amtplanted = AmtPlanted;
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/add-plant", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>() { "plantID", "x", "z" }, new List<string>() { PlantId, "1", "1".ToString() }, true);

                if (response.Contains("res=0"))
                {
                    amtplanted++;
                    updatePlantsPlantedText(amtplanted.ToString());
                }
            }
            catch (Exception)
            { } // dont need to put anything
        }

        public static async Task UnWitherPlantsAsync(UpdatePlantsUnWitheredText updatePlantsUnWitheredText)
        {
            try
            {
                List<Task> tasks = new List<Task>();

                foreach(string plantid in BinWeevils.Weevil.WitheredPlantIds)
                {
                    tasks.Add(UnWitherPlantsAsyncP(plantid, updatePlantsUnWitheredText));
                }

                await Task.WhenAll(tasks);
            }
            catch(Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static async Task UnWitherPlantsAsyncP(string PlantId, UpdatePlantsUnWitheredText updatePlantsUnWitheredText)
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/water-plant", true);
                if (await PhpCall.SendAndAwaitResponse(new List<string>() { "plantID" }, new List<string>() { PlantId }) == "res=0&err=1")
                {
                    BinWeevils.Weevil.UnWitheredPlantIds.Add(PlantId);
                    updatePlantsUnWitheredText(BinWeevils.Weevil.UnWitheredPlantIds.Count.ToString());
                }
            }
            catch (Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static async Task<bool> HarvestAllPerishablesAsync()
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/harvest-all-perishables", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>(), new List<string>(), false, false);

                if (response.Contains("responseCode=1"))
                    return true;
                else
                    return false;
            }
            catch(Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static async Task<bool> HarvestAllNonPerishablesAsync()
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("garden/harvest-all-non-perishables", true);
                string response = await PhpCall.SendAndAwaitResponse(new List<string>(), new List<string>(), false, false);

                if (response.Contains("responseCode=1"))
                    return true;
                else
                    return false;
            }
            catch (Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static async Task LevelWeevil()
        {
            try
            {
                await Task.Run(async () =>
                {
                    BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("nest/level-up", true);
                    for (int i = 0; i < 80; i++)
                    {
                        string response = await PhpCall.SendAndAwaitResponse(new List<string>(), new List<string>(), false, false);
                        foreach (string vars in response.Split('&'))
                            if (vars.Contains("level="))
                                if (vars.Replace("level=", "") != BinWeevils.Weevil.Level.ToString())
                                    BinWeevils.Weevil.Level = Convert.ToInt32(vars.Replace("level=", ""));
                                else return;
                    }
                });
            }
            catch (Exception x)
            {
                MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static async Task SolveWordSearch(UpdateWordSearchNewMulchAndXp updateWordSearchNewMulchAndXp, UpdateWeevilStats updateWeevilStats)
        {
            try
            {
                List<string> apis = PrepWordSearchApis();
                List<Task> tasks = new List<Task>();

                foreach(string api in apis)
                {
                    tasks.Add(SolveWordSearchP(updateWordSearchNewMulchAndXp, updateWeevilStats));
                }

                await Task.WhenAll(tasks);
            }
            catch(Exception) {} // dont want to show errors
        }

        private static List<string> PrepWordSearchApis()
        {
            List<string> apis = new List<string>();
            for(int i = 0; i < 15000; i++)
            {
                apis.Add("saveWordSearchProgress");
            }

            return apis;
        }

        private static async Task SolveWordSearchP(UpdateWordSearchNewMulchAndXp updateWordSearchNewMulchAndXp, UpdateWeevilStats updateWeevilStats)
        {
            try
            {
                BinWeevils.PHPCall PhpCall = new BinWeevils.PHPCall("saveWordSearchProgress");
                string response = await PhpCall.SendAndAwaitResponse(new List<string>() { "progress", "completed", "gridID", "userID" }, new List<string>() { Math.Random(0, 999999999) + "," + Math.Random(0, 999999999) + "," + Math.Random(0, 999999999), "1", Math.Random(0, 101), BinWeevils.Weevil.UserName });
                
                foreach(string vars in response.Split('&'))
                {
                    if (vars.Contains("mulch"))
                        BinWeevils.Weevil.Mulch = Convert.ToInt32(vars.Replace("mulch=", ""));
                    if (vars.Contains("xp"))
                        BinWeevils.Weevil.Xp = Convert.ToInt32(vars.Replace("xp=", ""));
                }

                updateWordSearchNewMulchAndXp(BinWeevils.Weevil.Mulch.ToString(), BinWeevils.Weevil.Xp.ToString());
                updateWeevilStats();
            }
            catch (Exception) { } // dont want to show errors
        }

        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.Threading;
using System.Runtime.Remoting.Messaging;
using System.Xml;
using Newtonsoft.Json;

namespace ThePlanter
{
    public partial class Form1 : Form
    {
        public Form f;
        private XmlDocument xmlDocument;

        public Form1()
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
            f = this;
        }

        private void PuwTextUpdate(string amtunwithered) { puw.Text = "Plants UnWithered: " + amtunwithered.ToString(); }

        private void PltTextUpdate(string amtplanted) { plt.Text = $"Planted: {amtplanted}/{BinWeevils.Weevil.InboxPlantIds.Count.ToString()}"; }

        private void WeevilStatsUpdate()
        {
            blk.Visible = false;
            mulch.Text = "Mulch: " + BinWeevils.ToReadableString(BinWeevils.Weevil.Mulch.ToString());
            dosh.Text = "Dosh: " + BinWeevils.ToReadableString(BinWeevils.Weevil.Dosh.ToString());
            lvl.Text = "Level: " + BinWeevils.ToReadableString(BinWeevils.Weevil.Level.ToString());
            act.Text = "Activated: " + (BinWeevils.Weevil.Activated ? "Yes" : "No");
            cs.Text = "Cs: " + (BinWeevils.Weevil.CanSpeak ? "Yes" : "No");
            xp.Text = "Xp: " + BinWeevils.ToReadableString(BinWeevils.Weevil.Xp.ToString());
            if (BinWeevils.Weevil.Level >= 80) xpn.Text = "Rxp: " + (BinWeevils.ToReadableString((BinWeevils.Weevil.Xp2 - BinWeevils.Weevil.Xp).ToString()).Contains("-") ? "Max Level" : BinWeevils.ToReadableString((BinWeevils.Weevil.Xp2 - BinWeevils.Weevil.Xp).ToString()));
            else
                xpn.Text = "Rxp: " + (BinWeevils.ToReadableString((BinWeevils.Weevil.Xp2 - BinWeevils.Weevil.Xp).ToString()).Contains("-") ? "Max Xp" : BinWeevils.ToReadableString((BinWeevils.Weevil.Xp2 - BinWeevils.Weevil.Xp).ToString()));
            food.Text = "Food: " + BinWeevils.Weevil.Food.ToString();
        }

        private void WeevilIdxTycUpdate()
        {
            idx.Text = "UserIDX: " + BinWeevils.Weevil.Idx.ToString();
            tycoon.Text = "Tycoon: " + (BinWeevils.Weevil.Tycoon ? "Yes" : "No");
        }

        private void WeevilNewMulchAndXpUpdate(string _mulch, string _xp)
        {
            nm.Text = "New Mulch: " + BinWeevils.ToReadableString(_mulch);
            nxp.Text = "New Xp: " + BinWeevils.ToReadableString(_xp);
            mulch.Text = "Mulch: " + BinWeevils.ToReadableString(_mulch);
            xp.Text = "Xp: " + BinWeevils.ToReadableString(_xp);
        }

        private async void Button1_Click(object sender, EventArgs e)
        {
            if (user.Text == "" || pass.Text == "")
                MessageBox.Show("Please fill out all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (await BinWeevils.Login(user.Text, pass.Text))
            {
                BinWeevils.Weevil.UserName = user.Text;
                BinWeevils.Weevil.Password = pass.Text;
                await BinWeevils.GetLoginDetailsAsync(WeevilIdxTycUpdate);
                BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate);

                BinWeevils.Weevil.LoggedIn = true;
                MessageBox.Show("Successfully logged in!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                BinWeevils.Weevil.LoggedIn = false;
                blk.Visible = true;
                MessageBox.Show("Username or Password is incorrect/User is banned", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button2_Click(object sender, EventArgs e) { BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate); }

        private async void Button4_Click(object sender, EventArgs e)
        {
            if (BinWeevils.Weevil.LoggedIn)
            {
                try
                {
                    BinWeevils.Weevil.WitheredPlantIds.Clear();
                    BinWeevils.Weevil.UnWitheredPlantIds.Clear();
                    puw.Text = "Plants UnWithered: 0";
                    string plantsresults = await BinWeevils.GetPlantConfigsAsync();

                    xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(plantsresults);

                    XmlNode xmlNode = xmlDocument.SelectSingleNode("/plantConfigs");
                    XmlNodeList xmlNodeList = xmlNode.SelectNodes("plant");

                    foreach(XmlNode plant in xmlNodeList)
                    {
                        if(plant.Attributes.GetNamedItem("cat").Value == "1" && BinWeevils.PlantStatePerishable(Convert.ToInt32(plant.Attributes.GetNamedItem("age").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("growTime").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("cycleTime").Value)) == "PERISHED")
                            BinWeevils.Weevil.WitheredPlantIds.Add(plant.Attributes.GetNamedItem("id").Value);
                    }

                    if (BinWeevils.Weevil.WitheredPlantIds.Count == 0)
                        MessageBox.Show("No withered plants were found on your account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                    {
                        await BinWeevils.UnWitherPlantsAsync(PuwTextUpdate);
                        MessageBox.Show($"Successfully unwithered {BinWeevils.Weevil.UnWitheredPlantIds.Count.ToString()}/{BinWeevils.Weevil.WitheredPlantIds.Count.ToString()} plants in your garden. Feel free to check their new states in the Plant Stats page!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception x) { MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button5_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                if (BinWeevils.Weevil.UnWitheredPlantIds.Count == 0)
                    MessageBox.Show("There are no unwithered plants to harvest!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    int harvested = await BinWeevils.HarvestUnWitheredPlantsAsync(PuwTextUpdate);
                    BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate);
                    MessageBox.Show($"Successfully harvested {harvested.ToString()}/{BinWeevils.Weevil.UnWitheredPlantIds.Count.ToString()} unwithered plants & updated weevil stats in Login page. Refresh PlantList to see updated plant states!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button6_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                try
                {
                    plantlist.Items.Clear();
                    string plantsresults = await BinWeevils.GetPlantConfigsAsync();

                    xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(plantsresults);

                    XmlNode xmlNode = xmlDocument.SelectSingleNode("/plantConfigs");
                    XmlNodeList xmlNodeList = xmlNode.SelectNodes("plant");

                    foreach (XmlNode plant in xmlNodeList)
                    {
                        if (plant.Attributes.GetNamedItem("cat").Value != "1")
                            plantlist.Items.Add(plant.Attributes.GetNamedItem("name").Value + ":" + plant.Attributes.GetNamedItem("id").Value + " | " + BinWeevils.PlantStateNonPerishable(Convert.ToInt32(plant.Attributes.GetNamedItem("age").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("growTime").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("cycleTime").Value)));
                        else
                            plantlist.Items.Add(plant.Attributes.GetNamedItem("name").Value + ":" + plant.Attributes.GetNamedItem("id").Value + " | " + BinWeevils.PlantStatePerishable(Convert.ToInt32(plant.Attributes.GetNamedItem("age").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("growTime").Value), Convert.ToInt32(plant.Attributes.GetNamedItem("cycleTime").Value)));
                    }

                    if (plantlist.Items.Count == 0)
                        MessageBox.Show("No plants found in your garden!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception x) { MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button7_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                if (plantlist.Items.Count == 0)
                    MessageBox.Show("Please click the get plant states button to gather the plants from your garden to check if they're harvestable or not!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    object[] items = new object[plantlist.Items.Count];
                    plantlist.Items.CopyTo(items, 0);

                    int harvested = await BinWeevils.HarvestPlantsAsync(items, PuwTextUpdate);
                    BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate);
                    MessageBox.Show($"Successfully harvested {harvested.ToString()}/{plantlist.Items.Count.ToString()} plants & updated weevil stats in Login page. Refresh PlantList to see updated plant states!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button9_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                DialogResult result = MessageBox.Show("Are you sure you would like to attempt and harvest all perishable plants? Note that you can only do this once per day.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(result == DialogResult.Yes)
                {
                    if(await BinWeevils.HarvestAllPerishablesAsync())
                    {
                        BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate);
                        MessageBox.Show("Successfully harvested all perishable plants in your garden & updated weevil stats in Login page!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                        MessageBox.Show("Couldn't harvest all perishable plants in your garden. This most likely means that you've already used this function and will have to wait until the next day to do it again. However, this could also mean that you just have so many plants that it took time to harvest, so feel free to try again just in case!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button8_Click(object sender, EventArgs e)
        {
            if (BinWeevils.Weevil.LoggedIn)
            {
                DialogResult result = MessageBox.Show("Are you sure you would like to attempt and harvest all perishable plants? Note that you can only do this once per day.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (await BinWeevils.HarvestAllNonPerishablesAsync())
                    {
                        BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate);
                        MessageBox.Show("Successfully harvested all non perishable plants in your garden & updated weevil stats in Login page!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                        MessageBox.Show("Couldn't harvest all non perishable plants in your garden. This most likely means that you've already used this function and will have to wait until the next day to do it again. However, this could also mean that you just have so many plants that it took time to harvest, so feel free to try again just in case!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Button3_Click(object sender, EventArgs e)
        {/*
            if(BinWeevils.Weevil.LoggedIn)
            {
                PhpCall = new BinWeevils.PHPCall("garden/get-plant-configs", true);
                int amtplanted = 0;

                try
                {
                    string plantsresults = PhpCall.SendAndAwaitResponse(new List<string>() { "userID" }, new List<string>() { BinWeevils.Weevil.UserName });

                    xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(plantsresults);

                    XmlNode xmlNode = xmlDocument.SelectSingleNode("/plantConfigs");
                    XmlNodeList xmlNodeList = xmlNode.SelectNodes("plant");

                    foreach(XmlNode plant in xmlNodeList)
                    {
                        if (plant.Attributes.GetNamedItem("name").Value == "Bling Tree")
                            amtplanted++;
                    }

                    if(amtplanted >= 10000)
                    {
                        MessageBox.Show("Sorry, it seems like you already have the right amount of plants in your garden!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }    
                }
                catch (Exception x) { MessageBox.Show("Something went wrong [" + x.ToString() + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

                Php2Call = new BinWeevils.PHP2Call("nest/getStoredGardenItemsAndSeeds");
                BinWeevils.Weevil.InboxPlantIds.Clear();
                string response = Php2Call.SendAndAwaitResponse(new List<string>() { "idx" }, new List<string>() { BinWeevils.Weevil.Idx.ToString() });

                if(response.Contains("{\"responseCode\":1,"))
                {
                    if(response.Contains("Bling Tree"))
                    {
                        dynamic o = JsonConvert.DeserializeObject(response);

                        foreach (var seeds in o.seeds)
                        {
                            foreach (var seedid in seeds.id)
                                if ((string)seeds.name == "Bling Tree")
                                    BinWeevils.Weevil.InboxPlantIds.Add((string)seedid);
                        }

                        if (BinWeevils.Weevil.InboxPlantIds.Count == 0)
                            MessageBox.Show("There was some problem in grabbing seedids!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else if (BinWeevils.Weevil.InboxPlantIds.Count >= 10000)
                            MessageBox.Show("Seems like you already have the required amount of plants to plant in your garden (if you don't already have that many planted). Please go to the Planter page to begin planting if you have to!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                        {
                            int amtneeded = (10000 - BinWeevils.Weevil.InboxPlantIds.Count);
                            int camt = BinWeevils.Weevil.InboxPlantIds.Count;
                            int requestsneeded = 0;
                            int arraypoints = 0;
                            int errors = 0;

                            DialogResult result = MessageBox.Show("You don't have enough plants generated to begin planting, would you like to start generating?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if(result == DialogResult.Yes)
                            {
                                pg.Text = $"Plants Generated: {BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000";

                                for(int i = 0; i < amtneeded; i++)
                                {
                                    if(arraypoints == 25)
                                    {
                                        arraypoints = 0;
                                        requestsneeded++;
                                    }
                                    arraypoints++;
                                }

                                if(requestsneeded == 0 && arraypoints != 0) // check if there is only a remainder first
                                {
                                    Task.Run(() =>
                                    {
                                        PhpCall = new BinWeevils.PHPCall("gardenshop/buy-seed", true);
                                        if (PhpCall.SendAndAwaitResponse(new List<string>() { "id", "quantity" }, new List<string>() { "169", arraypoints.ToString() }, true).Contains("res=1&err=1"))
                                        {
                                            BinWeevils.Weevil.InboxPlantIds.Clear();
                                            response = Php2Call.SendAndAwaitResponse(new List<string>() { "idx" }, new List<string>() { BinWeevils.Weevil.Idx.ToString() });
                                            if (response.Contains("{\"responseCode\":1,"))
                                            {
                                                if (response.Contains("Bling Tree"))
                                                {
                                                    o = JsonConvert.DeserializeObject(response);

                                                    foreach (var seeds in o.seeds)
                                                    {
                                                        foreach (var seedid in seeds.id)
                                                            if ((string)seeds.name == "Bling Tree")
                                                                BinWeevils.Weevil.InboxPlantIds.Add((string)seedid);
                                                    }

                                                    pg.Text = $"Plants Generated: {BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000";
                                                }
                                                else
                                                    MessageBox.Show("Something went wrong with checking for bling trees!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }
                                            else
                                                MessageBox.Show("Something went wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }).Wait();
                                }
                                else
                                {
                                    Task.Run(() =>
                                    {
                                        for(int i = 0; i < requestsneeded; i++)
                                        {
                                            PhpCall = new BinWeevils.PHPCall("gardenshop/buy-seed", true);
                                            if (!PhpCall.SendAndAwaitResponse(new List<string>() { "id", "quantity" }, new List<string>() { "169", "25" }, true).Contains("res=1&err=1"))
                                                errors++;
                                            else
                                            {
                                                camt = camt + 25;
                                                pg.Text = $"Plants Generated: {camt.ToString()}/10000";
                                            }
                                        }

                                        if(arraypoints != 0) // after doing requests, check if there are any remaining. if so, get the remaining ones needed.
                                        {
                                            PhpCall = new BinWeevils.PHPCall("gardenshop/buy-seed", true);
                                            if (!PhpCall.SendAndAwaitResponse(new List<string>() { "id", "quantity" }, new List<string>() { "169", arraypoints.ToString() }, true).Contains("res=1&err=1"))
                                                errors++;
                                            else
                                            {
                                                camt = camt + arraypoints;
                                                pg.Text = $"Plants Generated: {camt.ToString()}/10000";
                                            }
                                        }

                                        BinWeevils.Weevil.InboxPlantIds.Clear();
                                        response = Php2Call.SendAndAwaitResponse(new List<string>() { "idx" }, new List<string>() { BinWeevils.Weevil.Idx.ToString() });
                                        if (response.Contains("{\"responseCode\":1,"))
                                        {
                                            if (response.Contains("Bling Tree"))
                                            {
                                                o = JsonConvert.DeserializeObject(response);

                                                foreach (var seeds in o.seeds)
                                                {
                                                    foreach (var seedid in seeds.id)
                                                        if ((string)seeds.name == "Bling Tree")
                                                            BinWeevils.Weevil.InboxPlantIds.Add((string)seedid);
                                                }

                                                pg.Text = $"Plants Generated: {BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000";
                                            }
                                            else
                                                MessageBox.Show("Something went wrong with checking for bling trees!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                            MessageBox.Show("Something went wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }).Wait();
                                }

                                if (BinWeevils.Weevil.InboxPlantIds.Count >= 10000)
                                    MessageBox.Show("Successfully generated the right amount of seeds into your garden inbox. Feel free to go to the Planter page to start planting!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                else
                                    MessageBox.Show($"Was somehow unable to generate the right of seeds into your garden inbox. [{BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000 Gathered] [Total Errors: {errors.ToString()}]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        int amtneeded = (10000 - BinWeevils.Weevil.InboxPlantIds.Count);
                        int camt = BinWeevils.Weevil.InboxPlantIds.Count;
                        int requestsneeded = 0;
                        int arraypoints = 0;
                        int errors = 0;

                        DialogResult result = MessageBox.Show("You don't have enough plants generated to begin planting, would you like to start generating?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            pg.Text = $"Plants Generated: {BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000";

                            for (int i = 0; i < amtneeded; i++)
                            {
                                if (arraypoints == 25)
                                {
                                    arraypoints = 0;
                                    requestsneeded++;
                                }
                                arraypoints++;
                            }

                            if (requestsneeded == 0 && arraypoints != 0) // check if there is only a remainder first
                            {
                                Task.Run(() =>
                                {
                                    PhpCall = new BinWeevils.PHPCall("gardenshop/buy-seed", true);
                                    if (PhpCall.SendAndAwaitResponse(new List<string>() { "id", "quantity" }, new List<string>() { "169", arraypoints.ToString() }, true).Contains("res=1&err=1"))
                                    {
                                        BinWeevils.Weevil.InboxPlantIds.Clear();
                                        response = Php2Call.SendAndAwaitResponse(new List<string>() { "idx" }, new List<string>() { BinWeevils.Weevil.Idx.ToString() });
                                        if (response.Contains("{\"responseCode\":1,"))
                                        {
                                            if (response.Contains("Bling Tree"))
                                            {
                                                dynamic o = JsonConvert.DeserializeObject(response);

                                                foreach (var seeds in o.seeds)
                                                {
                                                    foreach (var seedid in seeds.id)
                                                        if ((string)seeds.name == "Bling Tree")
                                                            BinWeevils.Weevil.InboxPlantIds.Add((string)seedid);
                                                }

                                                pg.Text = $"Plants Generated: {BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000";
                                            }
                                            else
                                                MessageBox.Show("Something went wrong with checking for bling trees!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                            MessageBox.Show("Something went wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }).Wait();
                            }
                            else
                            {
                                Task.Run(() =>
                                {
                                    for (int i = 0; i < requestsneeded; i++)
                                    {
                                        PhpCall = new BinWeevils.PHPCall("gardenshop/buy-seed", true);
                                        if (!PhpCall.SendAndAwaitResponse(new List<string>() { "id", "quantity" }, new List<string>() { "169", "25" }, true).Contains("res=1&err=1"))
                                            errors++;
                                        else
                                        {
                                            camt = camt + 25;
                                            pg.Text = $"Plants Generated: {camt.ToString()}/10000";
                                        }
                                    }

                                    if (arraypoints != 0) // after doing requests, check if there are any remaining. if so, get the remaining ones needed.
                                    {
                                        PhpCall = new BinWeevils.PHPCall("gardenshop/buy-seed", true);
                                        if (!PhpCall.SendAndAwaitResponse(new List<string>() { "id", "quantity" }, new List<string>() { "169", arraypoints.ToString() }, true).Contains("res=1&err=1"))
                                            errors++;
                                        else
                                        {
                                            camt = camt + arraypoints;
                                            pg.Text = $"Plants Generated: {camt.ToString()}/10000";
                                        }
                                    }

                                    BinWeevils.Weevil.InboxPlantIds.Clear();
                                    response = Php2Call.SendAndAwaitResponse(new List<string>() { "idx" }, new List<string>() { BinWeevils.Weevil.Idx.ToString() });
                                    if (response.Contains("{\"responseCode\":1,"))
                                    {
                                        if (response.Contains("Bling Tree"))
                                        {
                                            dynamic o = JsonConvert.DeserializeObject(response);

                                            foreach (var seeds in o.seeds)
                                            {
                                                foreach (var seedid in seeds.id)
                                                    if ((string)seeds.name == "Bling Tree")
                                                        BinWeevils.Weevil.InboxPlantIds.Add((string)seedid);
                                            }

                                            pg.Text = $"Plants Generated: {BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000";
                                        }
                                        else
                                            MessageBox.Show("Something went wrong with checking for bling trees!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                    else
                                        MessageBox.Show("Something went wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }).Wait();
                            }

                            if (BinWeevils.Weevil.InboxPlantIds.Count >= 10000)
                                MessageBox.Show("Successfully generated the right amount of seeds into your garden inbox. Feel free to go to the Planter page to start planting!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else
                                MessageBox.Show($"Was somehow unable to generate the right of seeds into your garden inbox. [{BinWeevils.Weevil.InboxPlantIds.Count.ToString()}/10000 Gathered] [Total Errors: {errors.ToString()}]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                    MessageBox.Show("Something went wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);*/
        }

        private async void Button10_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                BinWeevils.Weevil.InboxPlantIds.Clear();
                BinWeevils.Weevil.FailedIds.Clear();
                int amtplanted = 0;

                string plantsresults = await BinWeevils.GetPlantConfigsAsync();

                xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(plantsresults);

                XmlNode xmlNode = xmlDocument.SelectSingleNode("/plantConfigs");
                XmlNodeList xmlNodeList = xmlNode.SelectNodes("plant");

                foreach (XmlNode plant in xmlNodeList)
                {
                    if (plant.Attributes.GetNamedItem("name").Value == "Bling Tree")
                        amtplanted++;
                }

                if (amtplanted >= 10000)
                {
                    MessageBox.Show("Sorry, it seems like you already have the right amount of plants in your garden!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string response = await BinWeevils.GetPlantInboxAsync();

                if(response.Contains("{\"responseCode\":1,"))
                {
                    if (response.Contains("Bling Tree"))
                    {
                        dynamic o = JsonConvert.DeserializeObject(response);

                        foreach (var seeds in o.seeds)
                        {
                            foreach (var seedid in seeds.id)
                                if ((string)seeds.name == "Bling Tree")
                                    BinWeevils.Weevil.InboxPlantIds.Add((string)seedid);
                        }

                        if (BinWeevils.Weevil.InboxPlantIds.Count == 0)
                            MessageBox.Show("There was some problem in grabbing seedids!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else if (BinWeevils.Weevil.InboxPlantIds.Count >= 10000)
                        {
                            await Task.Run(async () => await BinWeevils.PlantSeedsAsync(amtplanted, PltTextUpdate));
                            amtplanted = Convert.ToInt32(plt.Text.Split(':')[1].Split('/')[0].Replace(" ", ""));
                            /*for(int i = 0; i < BinWeevils.Weevil.InboxPlantIds.Count; i++)
                            {
                                PhpCall = new BinWeevils.PHPCall("garden/add-plant", true);
                                if(PhpCall.SendAndAwaitResponse(new List<string>() { "plantID", "x", "z" }, new List<string>() { BinWeevils.Weevil.InboxPlantIds[i], "1", "1".ToString() }, true).Contains("res=0"))
                                {
                                    amtplanted++;
                                    plt.Text = $"Planted: {amtplanted.ToString()}/{BinWeevils.Weevil.InboxPlantIds.Count.ToString()}";

                                    if(amtplanted >= BinWeevils.Weevil.InboxPlantIds.Count)
                                    {
                                        MessageBox.Show($"Successfully planted {amtplanted.ToString()}/{BinWeevils.Weevil.InboxPlantIds.Count.ToString()} plants into your garden!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }
                                }
                            }*/

                            if(BinWeevils.Weevil.FailedIds.Count != 0)
                            {
                                await Task.Run(async () => await BinWeevils.PlantFailedSeedsAsync(amtplanted, PltTextUpdate));
                                amtplanted = Convert.ToInt32(plt.Text.Split(':')[1].Split('/')[0].Replace(" ", ""));
                            }

                            if (amtplanted >= BinWeevils.Weevil.InboxPlantIds.Count)
                            {
                                MessageBox.Show($"Successfully planted {amtplanted.ToString()}/{BinWeevils.Weevil.InboxPlantIds.Count.ToString()} plants into your garden!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            plt.Text = $"Planted: {amtplanted.ToString()}/{BinWeevils.Weevil.InboxPlantIds.Count.ToString()}";
                            MessageBox.Show($"There was apparently some kind of problem in planting in your garden. Planted {amtplanted.ToString()}/{BinWeevils.Weevil.InboxPlantIds.Count.ToString()} plants!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                            MessageBox.Show("Seems like you don't have enough of the right plants to plant in your garden. Please go to the Gen Plants page and generate some to continue!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                        MessageBox.Show("Seems like you don't have any of the right plants to plant in your garden. Please go to the Gen Plants page and generate some to continue!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                    MessageBox.Show("Something went wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button11_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                if(BinWeevils.Weevil.Xp2 - BinWeevils.Weevil.Xp <= 0 && BinWeevils.Weevil.Level != 80)
                {
                    await BinWeevils.LevelWeevil();
                    BinWeevils.GetWeevilStatsAsync(WeevilStatsUpdate);
                    MessageBox.Show($"Successfully finished leveling your weevil {BinWeevils.Weevil.UserName} to level {BinWeevils.Weevil.Level.ToString()} and updated the rest of your weevil stats on the Login page!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Sorry, either you're already top level which means you have max amount of XP and cannot level up anymore, or you just don't have enough XP to level up yet!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void Button12_Click(object sender, EventArgs e)
        {
            if(BinWeevils.Weevil.LoggedIn)
            {
                DialogResult result = MessageBox.Show("Are you sure you would like to do this? You will only be able to do this one time per weevil.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                    await Task.Run(async () => await BinWeevils.SolveWordSearch(WeevilNewMulchAndXpUpdate, WeevilStatsUpdate));
            }
            else
                MessageBox.Show("Please login to be able to continue using the tool!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
            Environment.Exit(1);
        }
    }
}

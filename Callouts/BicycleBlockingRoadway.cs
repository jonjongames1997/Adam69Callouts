using CalloutInterfaceAPI;
using Rage;
using Rage.Native;
using Adam69Callouts.Common;

namespace Adam69Callouts.Callouts
{

    [CalloutInterface("[Adam69 Callouts] Bicycle Blocking Roadway", CalloutProbability.Medium, "Bicycle obstructing roadway", "Code2", "LSPD")]

    public class BicycleBlockingRoadway : Callout
    {
        private static readonly string[] BicycleList = new string[] { "bmx", "cruiser", "fixter", "scorcher", "tribike", "tribike2", "tribike3" };
        private static readonly Random random = new Random();
        private static Vehicle thebike;
        private static Blip blip;
        private static Vector3 spawnpoint;

        // Traffic control
        private static bool trafficStopped = false;
        private static bool trafficOverrideEnabled = false;

        private static float savedVehicleDensity = 1f;
        private static float savedRandomVehicleDensity = 1f;
        private static float savedParkedVehicleDensity = 1f;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Possible locations for the bicycle blocking the roadway
            List<Vector3> list = new()
            {
                new(-1146.43f, -1496.17f, 4.37f),
                new(898.76f, -2458.87f, 28.61f),
                new(969.30f, -1436.41f, 31.41f),
                new(-113.87f, 6417.88f, 31.44f),
                new(1694.77f, 4643.75f, 43.62f),
                new(1704.11f, 3808.54f, 35.01f),
            };
            spawnpoint = LocationChooser.ChooseNearestLocation(list);
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of a bicycle blocking traffic");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("Adam69Callouts_Bicycle_Blocking_Roadway", spawnpoint);
            CalloutMessage = "Abandoned bicycle left in the street";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableLogs)
            {
                Game.LogTrivial("[Adam69 Callouts LOG]: Bicycle Blocking Roadway callout accepted!");
            }

            Game.DisplayNotification("web_adam69callouts", "web_adam69callouts", "~w~Adam69 Callouts", "~w~Bicycle Blocking Roadway", "~b~Dispatch~w~: The vehicle has been spotted! Respond ~r~Code2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Respond_Code_2_Audio");

            thebike = new Vehicle(BicycleList[random.Next(BicycleList.Length)], spawnpoint, 0f);
            thebike.IsPersistent = true;

            thebike.IsStolen = false;

            blip = thebike.AttachBlip();
            blip.Color = System.Drawing.Color.Yellow;
            blip.Alpha = 0.8f;
            blip.IsRouteEnabled = true;

            // Stop traffic around the spawn point
            StopTraffic();

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (thebike != null && thebike.Exists()) thebike.Delete();
            if (blip != null && blip.Exists()) blip.Delete();

            if (trafficStopped) RestoreTraffic();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (trafficOverrideEnabled)
            {
                try
                {
                    float target = Settings.TrafficDensityMultiplier;
                    NativeFunction.Natives.SET_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME(target);
                    NativeFunction.Natives.SET_RANDOM_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME(target);
                    NativeFunction.Natives.SET_PARKED_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME(target);
                }
                catch
                {

                }
            }

            if (Game.IsKeyDown(Settings.RequestTowTruck))
            {
                Adam69Callouts.Common.PolicingRedefinedCompat.RequestTowService(thebike);
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Tow_Truck_Audio");
            }

            if (thebike != null && thebike.Exists() && MainPlayer.DistanceTo(thebike) <= 10f)
            {
                if (Settings.HelpMessages)
                {
                    Game.DisplayHelp("Deal with the situation as you see fit.", 5000);
                    Settings.HelpMessages = false;
                }
            }

            if (MainPlayer.IsDead)
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();

                    bigMessage.MessageInstance.ShowColoredShard("Callout Failed!", "~r~You have failed the callout.", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);

                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Failed_Audio_01");
                }
                else
                {
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Failed_Roasted_Audio_01");
                }

                End();
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                if (Settings.MissionMessages)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "You are now ~g~CODE4~w~.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                }

                End();
            }

            base.Process();
        }

        public override void End()
        {
            if (thebike != null && thebike.Exists()) thebike.Dismiss();
            if (blip != null && blip.Exists()) blip.Delete();
            Game.DisplayNotification("web_adam69callouts", "web_adam69callouts", "~w~Adam69 Callouts", "~w~Vehicle Blocking Crosswalk", "~b~You~w~: Dispatch, we are ~g~CODE4~w~. Show me back 10-8.");

            // Restore traffic when the callout ends
            if (trafficStopped) RestoreTraffic();

            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("Callout Completed!", "You are now ~g~CODE 4~w~.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Completed_Audio");
            }
            else
            {
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Completed_Audio");
            }

            if (Settings.EnableLogs)
            {
                Game.LogTrivial("[Adam69 Callouts LOG]: Bicycle Blocking Roadway callout is CODE4!");
            }

            base.End();
        }

        private static void StopTraffic()
        {
            try
            {
              
                NativeFunction.Natives.CLEAR_AREA_OF_VEHICLES(spawnpoint.X, spawnpoint.Y, spawnpoint.Z, Settings.TrafficStopRadius, false, false, false, false, false);

               
                savedVehicleDensity = Settings.TrafficRestoreMultiplier;
                savedRandomVehicleDensity = Settings.TrafficRestoreMultiplier;
                savedParkedVehicleDensity = Settings.TrafficRestoreMultiplier;

                
                trafficOverrideEnabled = true;
                trafficStopped = true;

                if (Settings.EnableLogs)
                {
                    Game.LogTrivial("[Adam69 Callouts LOG]: Traffic stopped around bicycle spawnpoint.");
                }
            }
            catch
            {
                
            }
        }

        private static void RestoreTraffic()
        {
            try
            {
               
                trafficOverrideEnabled = false;

                
                NativeFunction.Natives.SET_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME(savedVehicleDensity);
                NativeFunction.Natives.SET_RANDOM_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME(savedRandomVehicleDensity);
                NativeFunction.Natives.SET_PARKED_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME(savedParkedVehicleDensity);

                trafficStopped = false;

                if (Settings.EnableLogs)
                {
                    Game.LogTrivial("[Adam69 Callouts LOG]: Traffic restored after bicycle callout.");
                }
            }
            catch
            {
                // Fail silently
            }
        }

    }
}

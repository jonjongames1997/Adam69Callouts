using CalloutInterfaceAPI;
using Adam69Callouts.Common;

namespace Adam69Callouts.Callouts
{
    [CalloutInterface("[Adam69 Callouts] Abandoned Vehicle", CalloutProbability.Medium, "Abandoned vehicle reported", "Code 2", "LEO")]

    public class AbandonedVehicle : Callout
    {
        private static Vehicle _vehicle;
        private static Vector3 _spawnPoint;
        private static Blip _vehicleBlip;

        public override bool OnBeforeCalloutDisplayed()
        {
            _spawnPoint = World.GetNextPositionOnStreet(MainPlayer.Position.Around(500f));
            CalloutInterfaceAPI.Functions.SendMessage(this, "Reports of an Abandoned Vehicle");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("Adam69Callouts_Abandoned_Vehicle_Callout_Audio", _spawnPoint);
            CalloutMessage = "Abandoned Vehicle Reported";
            CalloutPosition = _spawnPoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            
            if (Settings.EnableLogs)
            {
                Game.LogTrivial("[Adam69 Callouts LOG]: Abandoned Vehicle callout accepted!");
                LoggingManager.Log("Adam69 Callouts: Abandoned Vehicle callout accepted!");
            }

            Game.DisplayNotification("web_adam69callouts", "web_adam69callouts", "~w~Adam69 Callouts", "~w~Abandoned Vehicle", "~b~Dispatch~w~: The vehicle has been spotted! Respond ~r~Code 2~w~.");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Respond_Code_2_Audio");

            _vehicle = new Vehicle(_spawnPoint);
            if (_vehicle.IsValid())
            {
                _vehicle.IsPersistent = true;

                _vehicleBlip = _vehicle.AttachBlip();
                _vehicleBlip.Color = System.Drawing.Color.Yellow;
                _vehicleBlip.Alpha = 0.5f;
                _vehicleBlip.IsRouteEnabled = true;
                _vehicle.Exists();
            }
            else
            {
                if (Settings.EnableLogs)
                {
                    Game.LogTrivial("[Adam69 Callouts LOG]: Failed to create vehicle.");
                    LoggingManager.Log("Adam69 Callouts: Failed to create vehicle");
                }
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (_vehicle != null && _vehicle.Exists()) _vehicle.Delete();
            if (_vehicleBlip != null && _vehicleBlip.Exists()) _vehicleBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if (Game.IsKeyDown(Settings.RequestTowTruck))
            {
                Adam69Callouts.Common.PolicingRedefinedCompat.Slow(true);
                Adam69Callouts.Common.PolicingRedefinedCompat.IsActive();
                Adam69Callouts.Common.PolicingRedefinedCompat.RunVehicleThroughDispatch(_vehicle, true, true, true);
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Tow_Truck_Audio");
            }

            if (MainPlayer.DistanceTo(_vehicle) <= 10f)
            {
                if (Settings.HelpMessages)
                {
                    Game.DisplayHelp("Deal with the situation as you see fit.");
                }
                else
                {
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

                if (Settings.EnableLogs)
                {
                    LoggingManager.Log("Adam69 Callouts: Abandoned Vehicle callout failed!");
                }

                End();
            }

            if (Game.IsKeyDown(Settings.EndCall))
            {
                End();
            }

            base.Process();
        }

        public override void End()
        {
            if (_vehicle.Exists()) _vehicle.Dismiss();
            if (_vehicleBlip.Exists()) _vehicleBlip.Delete();
            Game.DisplayNotification("web_adam69callouts", "web_adam69callouts", "~w~Adam69 Callouts", "~w~Abandoned Vehicle", "~b~You~w~: Dispatch, we are ~g~CODE 4~w~. Show me back 10-8.");
            Adam69Callouts.Common.PolicingRedefinedCompat.Clear();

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

            base.End();

            if (Settings.EnableLogs)
            {
                Game.LogTrivial("[Adam69 Callouts LOG]: Abandoned Vehicle callout is CODE 4!");

                LoggingManager.Log("Adam69 Callouts: Abandoned Vehicle callout is CODE 4!");
            }
        }
    }
}
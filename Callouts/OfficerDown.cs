using Rage;
using Rage.Native;
using Adam69Callouts.Common;
using CalloutInterfaceAPI;

namespace Adam69Callouts.Callouts
{


    [CalloutInterface("[Adam69 Callouts] Officer Down", CalloutProbability.Medium, "Reports of an officer down", "Code3", "LEO")]

    public class OfficerDown : Callout
    {

        private static readonly string[] pedsList = new string[] { "s_f_y_cop_01", "s_m_y_cop_01", "csb_cop", "s_f_y_sheriff_01", "s_m_y_sheriff_01", "s_m_y_hwaycop_01", "s_m_m_security_01", "s_f_y_ranger_01", "s_m_y_ranger_01" };
        private Ped suspect;
        private Ped officer;
        private Blip copBlip;
        private Vehicle emergencyVehicle;
        private static readonly string[] officerVehicle = new string[] { "police", "police2", "police3", "police4", "police5", "polgauntlet", "poldominator10", "poldorado", "polgreenwood", "polimpaler5", "polimpaler6", "polcaracara", "polcoquette4", "polfaction2", "polterminus", "dilettante2", "fbi", "pbus", "policeb", "pranger", "riot", "riot2", "sheriff", "sheriff2", "policeb2" };
        private Blip officerVehicleBlip;
        private Vector3 spawnpoint;
        private Vector3 vehicleSpawn;
        private Vector3 susSpawn;
        private float vehicleHeading;
        private float officerheading;
        private float susHeading;
        private Blip suspectBlip;
        private int counter;
        private string malefemale;
        private static readonly int armorCount = 1500;
        private bool suspectStartedShooting = false;
        private static readonly Vector3 stripClubPosition = new Vector3(127.0f, -1297.0f, 29.2f);

        public static bool IsDlcInstalled(string dlcName)
        {
            uint dlcHash = Game.GetHashKey(dlcName);
            return NativeFunction.CallByName<bool>("IS_DLC_PRESENT", dlcHash);
        }

        public override bool OnBeforeCalloutDisplayed()
        {
            if (!DLCManager.AreRequiredDLCsInstalled())
            {
                string missing = DLCManager.GetMissingDLC();
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "~r~DLC Missing", "~w~Adam69 Callouts", $"Required DLC '{missing}' is not installed. This callout will not function properly.");
                Game.LogTrivial("Adam69 Callouts [LOG]: Required DLC '" + missing + "' is not installed. This callout will not function properly.");
                LoggingManager.Log("Adam69 Callouts [LOG]: Required DLC '" + missing + "' is not installed. This callout will not function properly.");
                return false;
            }

            spawnpoint = new(132.69f, -1308.34f, 29.03f);
            officerheading = 318.26f;
            susSpawn = new Vector3(118.5986f, -1289.3770f, 28.2614f);
            susHeading = 286.0643f;
            vehicleSpawn = new(140.00f, -1308.37f, 29.00f);
            vehicleHeading = 46.70f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("Adam69Callouts_Officer_Down_Crimes_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Officer Down Reported by an unkown civilian");
            CalloutMessage = "Officer Down Reported";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableLogs)
            {
                Game.LogTrivial("Adam69 Callouts [LOG]: Officer Down callout has been accepted!");
            }

            Game.DisplayNotification("web_adam69callouts", "web_adam69callouts", "~w~Adam69 Callouts", "~w~Officer Down", "~b~Dispatch~w~: The suspect has been spotted! Respond ~r~Code3~w~.");


            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Respond_Code_3_Audio");

            officer = new Ped(pedsList[new Random().Next((int)pedsList.Length)], spawnpoint, 0f);
            officer.IsPersistent = true;
            officer.BlockPermanentEvents = true;
            officer.Kill();
            officer.IsValid();
            officer.Exists();

            NativeFunction.Natives.APPLY_PED_DAMAGE_PACK(officer, "TD_PISTOL_FRONT", 1f, 1f);

            emergencyVehicle = new Vehicle(officerVehicle[new Random().Next((int)officerVehicle.Length)], vehicleSpawn, 0f);
            emergencyVehicle.IsPersistent = true;
            emergencyVehicle.IsValid();
            emergencyVehicle.Exists();

            suspect = new Ped(susSpawn);
            suspect.IsPersistent = true;
            suspect.IsValid();
            suspect.BlockPermanentEvents = true;
            suspect.Exists();

            copBlip = officer.AttachBlip();
            copBlip.Color = System.Drawing.Color.Blue;
            copBlip.IsRouteEnabled = true;
            copBlip.Exists();

            suspectBlip = suspect.AttachBlip();
            suspectBlip.Color = System.Drawing.Color.Red;
            suspectBlip.Exists();

            try
            {
                // Ensure the cop vehicle exists and is valid
                if (emergencyVehicle != null && emergencyVehicle.IsValid())
                {
                    // Turn on emergency lights
                    emergencyVehicle.IsSirenOn = true; // Activates the siren and emergency lights
                    emergencyVehicle.IsSirenSilent = true; // Keeps the siren silent while lights are active (optional)
                    emergencyVehicle.LockStatus = VehicleLockStatus.Locked; // Locks the vehicle
                }
                else
                {
                    if (Settings.EnableLogs)
                    {
                        Game.LogTrivial("Emergency Vehicle is null or invalid. Cannot enable emergency lights.");
                        LoggingManager.Log("Adam69 Callouts [LOG]: " + LogLevel.Error);
                        LoggingManager.Log("Adam69 Callouts [LOG]: " + LogLevel.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                Game.LogTrivial("Adam69 Callouts [LOG]: Error enabling emergency lights: " + ex.Message);
                LoggingManager.Log("Adam69 Callouts [LOG]: Error enabling emergency lights: " + ex.Message);
                LoggingManager.Log("Adam69 Callouts [LOG]: Error enabling emergency lights: " + ex.StackTrace);
                LoggingManager.Log("Adam69 Callouts [LOG]: Please report this issue on the Adam69 Callouts Discord server: https://discord.gg/N9KgZx4KUn");
            }

            officerVehicleBlip = emergencyVehicle.AttachBlip();
            officerVehicleBlip.Color = System.Drawing.Color.LightBlue;

            if (suspect.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            counter = 0;
            suspectStartedShooting = false;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect != null && suspect.Exists()) suspect.Delete();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
            if (copBlip != null && copBlip.Exists()) copBlip.Delete();
            if (officer != null && officer.Exists()) officer.Delete();
            if (officerVehicleBlip != null && officerVehicleBlip.Exists()) officerVehicleBlip.Delete();
            if (copBlip != null && copBlip.Exists()) copBlip.Delete();
            if (emergencyVehicle != null && emergencyVehicle.Exists()) emergencyVehicle.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (officer != null && officer.Exists() && Helper.MainPlayer != null && Helper.MainPlayer.Exists())
            {
                float distanceToOfficer = Helper.MainPlayer.Position.DistanceTo(officer.Position);
                if (distanceToOfficer <= 10f)
                {
                    if (Settings.HelpMessages)
                    {
                        Game.DisplayHelp("Press ~y~" + Settings.Dialog.ToString() + "~w~ to Call in a officer down to ~b~dispatch~w~.");
                    }

                    if (!suspectStartedShooting && suspect != null && suspect.Exists())
                    {
                        suspectStartedShooting = true;

                        suspect.Tasks.Clear();

                        GameFiber.StartNew(() =>
                        {
                            suspect.Tasks.FollowNavigationMeshToPosition(stripClubPosition, 2.0f, -1);

                            int waitTicks = 0;
                            while (suspect != null && suspect.Exists() && suspect.Position.DistanceTo2D(stripClubPosition) > 3f && waitTicks < 1000)
                            {
                                GameFiber.Yield();
                                waitTicks++;
                            }

                            if (suspect != null && suspect.Exists())
                            {
                                // Equip weapon and armour
                                suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
                                suspect.Armor = armorCount;

                                // Make suspect aggressive toward the player
                                suspect.Tasks.Clear();
                                suspect.Tasks.FightAgainst(Helper.MainPlayer);

                                // Request backup and play shots fired audio
                                Adam69Callouts.Common.PolicingRedefinedCompat.RequestPanicBackup(spawnpoint);
                                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_ShotsFired_Audio_Remastered_01");

                                if (Settings.EnableLogs)
                                {
                                    Game.LogTrivial("[Adam69 Callouts LOG]: Suspect started shooting inside strip club.");
                                }
                            }
                        });
                    }

                    if (Game.IsKeyDown(Settings.Dialog))
                    {
                        counter++;

                        if (counter == 1)
                        {
                            Game.DisplaySubtitle("~b~You~w~: Dispatch, we got an officer down, requesting medic but have them stage a few blocks away from the scene until the scene is secured.");
                        }
                        if (counter == 2)
                        {
                            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_OfficerDown_Audio_2");
                            Adam69Callouts.Common.PolicingRedefinedCompat.RequestPanicBackup(spawnpoint);
                            Adam69Callouts.Common.PolicingRedefinedCompat.RequestCode3Ambulance(spawnpoint);
                        }
                        if (counter == 3)
                        {
                            if (suspect != null && suspect.Exists())
                            {
                                suspect.Tasks.FightAgainst(Helper.MainPlayer);
                                suspect.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 500, true);
                                suspect.Armor = armorCount;
                            }
                            Helper.MainPlayer.Armor = armorCount;
                        }
                        if (counter == 4)
                        {
                            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_ShotsFired_Audio_Remastered_01");
                            Adam69Callouts.Common.PolicingRedefinedCompat.RequestPanicBackup(MainPlayer);
                        }
                    }

                    if (Helper.MainPlayer.IsDead)
                    {
                        if (Settings.MissionMessages)
                        {
                            BigMessageThread bigMessage = new BigMessageThread();
                            bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Failed_Audio_01");
                        }
                        else
                        {
                            Settings.MissionMessages = false;
                            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Failed_Audio_01");
                        }

                        End();
                    }

                    if (Game.IsKeyDown(Settings.EndCall))
                    {
                        End();
                    }
                }
            }

            base.Process();
        }

        public override void End()
        {
            if (officer != null && officer.Exists()) officer.WarpIntoVehicle(emergencyVehicle, -1);
            if (officer != null && officer.Exists()) officer.Dismiss();
            if (copBlip != null && copBlip.Exists()) copBlip.Delete();
            if (suspect != null && suspect.Exists()) suspect.Dismiss();
            if (suspectBlip != null && suspectBlip.Exists()) suspectBlip.Delete();
            if (emergencyVehicle != null && emergencyVehicle.Exists()) emergencyVehicle.Delete();
            if (officerVehicleBlip != null && officerVehicleBlip.Exists()) officerVehicleBlip.Delete();
            Game.DisplayNotification("web_adam69callouts", "web_adam69callouts", "~w~Adam69 Callouts", "~w~Officer Down", "~b~You~w~: We are Code4. Show me back10-8!");
            base.End();


            if (Settings.MissionMessages)
            {
                BigMessageThread bigMessage = new BigMessageThread();

                bigMessage.MessageInstance.ShowColoredShard("CODE4", "The scene is now secure.", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);

                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Completed_Audio");
            }
            else
            {
                Settings.MissionMessages = false;
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("Adam69Callouts_Callout_Completed_Audio");
            }


            if (Settings.EnableLogs)
            {
                Game.LogTrivial("Adam69 Callouts [LOG]: Officer Down callout is code4!");
            }
            else
            {
                Settings.EnableLogs = false;
            }

        }

    }
}
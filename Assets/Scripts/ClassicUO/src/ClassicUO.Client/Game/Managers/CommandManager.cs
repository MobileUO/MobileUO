// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Collections.Generic;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Scenes;
using ClassicUO.Input;
using ClassicUO.Resources;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Game.Managers
{
    internal sealed class CommandManager
    {
        private readonly Dictionary<string, Action<string[]>> _commands = new Dictionary<string, Action<string[]>>();
        private readonly World _world;

        public CommandManager(World world)
        {
            _world = world;
        }

        public void Initialize()
        {
            Register
            (
                "info",
                s =>
                {
                    if (_world.TargetManager.IsTargeting)
                    {
                        _world.TargetManager.CancelTarget();
                    }

                    _world.TargetManager.SetTargeting(CursorTarget.SetTargetClientSide, CursorType.Target, TargetType.Neutral);
                }
            );

            Register
            (
                "datetime",
                s =>
                {
                    if (_world.Player != null)
                    {
                        GameActions.Print(_world, string.Format(ResGeneral.CurrentDateTimeNowIs0, DateTime.Now));
                    }
                }
            );

            Register
            (
                "hue",
                s =>
                {
                    if (_world.TargetManager.IsTargeting)
                    {
                        _world.TargetManager.CancelTarget();
                    }

                    _world.TargetManager.SetTargeting(CursorTarget.HueCommandTarget, CursorType.Target, TargetType.Neutral);
                }
            );


            Register
            (
                "debug",
                s =>
                {
                    CUOEnviroment.Debug = !CUOEnviroment.Debug;

                }
            );

            // MobileUO: allow weather effects to be tested without a server weather packet.
            Register("weather", WeatherCommand);
        }

        // MobileUO: generate weather locally using the same types, density and temperature as a server packet.
        private void WeatherCommand(string[] args)
        {
            if (args.Length < 2 || args.Length > 3)
            {
                PrintWeatherHelp();
                return;
            }

            WeatherType type;

            switch (args[1].ToLowerInvariant())
            {
                case "rain":
                case "0":
                case "0x00":
                    type = WeatherType.WT_RAIN;
                    break;
                case "stormapproach":
                case "1":
                case "0x01":
                    type = WeatherType.WT_STORM_APPROACH;
                    break;
                case "snow":
                case "2":
                case "0x02":
                    type = WeatherType.WT_SNOW;
                    break;
                case "stormbrewing":
                case "3":
                case "0x03":
                    type = WeatherType.WT_STORM_BREWING;
                    break;
                case "clear":
                case "254":
                case "0xfe":
                    type = WeatherType.WT_INVALID_0;
                    break;
                case "255":
                case "0xff":
                    type = WeatherType.WT_INVALID_1;
                    break;
                default:
                    PrintWeatherHelp();
                    return;
            }

            byte density = 70;

            if (args.Length == 3 && (!byte.TryParse(args[2], out density) || density > 70))
            {
                PrintWeatherHelp();
                return;
            }

            // MobileUO: use ServUO's default temperatures of +15 for rain and -15 for snow.
            byte temperature = type == WeatherType.WT_SNOW ? unchecked((byte)-15) : (byte)15;

            if (type == WeatherType.WT_INVALID_0 || type == WeatherType.WT_INVALID_1)
            {
                density = temperature = 0;
            }

            // MobileUO: reset first so the same weather type can be regenerated with a different density.
            _world.Weather.Reset();
            _world.Weather.Generate(type, density, temperature);
        }

        // MobileUO: display the weather command's supported arguments in the system journal.
        private void PrintWeatherHelp()
        {
            GameActions.Print(_world, "Usage: -weather <type> [density]");
            GameActions.Print(_world, "Types: rain (0), stormapproach (1), snow (2), stormbrewing (3), clear (254/255)");
            GameActions.Print(_world, "Density: 0-70 particles (default 70)");
            GameActions.Print(_world, "Example: -weather snow 25");
        }

        public void Register(string name, Action<string[]> callback)
        {
            name = name.ToLower();

            if (!_commands.ContainsKey(name))
            {
                _commands.Add(name, callback);
            }
            else
            {
                Log.Error($"Attempted to register command: '{name}' twice.");
            }
        }

        public void UnRegister(string name)
        {
            name = name.ToLower();

            if (_commands.ContainsKey(name))
            {
                _commands.Remove(name);
            }
        }

        public void UnRegisterAll()
        {
            _commands.Clear();
        }

        public void Execute(string name, params string[] args)
        {
            name = name.ToLower();

            if (_commands.TryGetValue(name, out Action<string[]> action))
            {
                action.Invoke(args);
            }
            else
            {
                Log.Warn($"Command: '{name}' not exists");
            }
        }

        public void OnHueTarget(Entity entity)
        {
            if (entity != null)
            {
                _world.TargetManager.Target(entity);
            }

            Mouse.LastLeftButtonClickTime = 0;
            GameActions.Print(_world, string.Format(ResGeneral.ItemID0Hue1, entity.Graphic, entity.Hue));
        }
    }
}
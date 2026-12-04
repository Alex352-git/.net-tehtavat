using System;
using System.IO;
using Raylib_cs;

namespace lunarlanding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program game = new Program();
            game.Run();
        }

        Texture2D fire;
        Texture2D shipimage;
        Sound engineSound;
        Sound crashSound;
        Sound winSound;

        const float EngineVolume = 0.35f;
        const float CrashVolume = 0.6f;
        const float WinVolume = 0.6f;

        float ship_y = 8;
        float ship_velocity = 0;
        float gravity_acceleration = 100;
        float engine_acceleration = -300;

        float fuel = 100;
        bool crashed = false;
        bool landed = false;

        void Run()
        {
            Raylib.InitWindow(800, 600, "Lunar Landing");
            Raylib.InitAudioDevice();
            Raylib.SetTargetFPS(60);

            fire = Raylib.LoadTexture(Path.Combine(AppContext.BaseDirectory, "fire13.png"));
            shipimage = Raylib.LoadTexture("playerShip2_green.png");
            engineSound = Raylib.LoadSound(Path.Combine(AppContext.BaseDirectory, "engine.mp3"));
            crashSound = Raylib.LoadSound(Path.Combine(AppContext.BaseDirectory, "crash.wav"));
            winSound = Raylib.LoadSound(Path.Combine(AppContext.BaseDirectory, "win.mp3"));

            Raylib.SetSoundVolume(engineSound, EngineVolume);
            Raylib.SetSoundVolume(crashSound, CrashVolume);
            Raylib.SetSoundVolume(winSound, WinVolume);

            while (!Raylib.WindowShouldClose())
            {
                float delta_time = Raylib.GetFrameTime();

                int ship_x = 400 - shipimage.Width / 2;
                int ground_y = 560;

                bool thrusting = false;

                if (Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    ship_y = 8;
                    ship_velocity = 0;
                    fuel = 100;
                    crashed = false;
                    landed = false;

                    Raylib.StopSound(engineSound);
                    Raylib.StopSound(crashSound);
                    Raylib.StopSound(winSound);
                }

                // Only move while flying.
                if (!crashed && !landed)
                {
                    float acceleration = gravity_acceleration;

                    if (Raylib.IsKeyDown(KeyboardKey.Space) && fuel > 0)
                    {
                        acceleration += engine_acceleration;
                        fuel = MathF.Max(0, fuel - 20 * delta_time);
                        thrusting = true;
                    }

                    ship_velocity += acceleration * delta_time;
                    ship_y += ship_velocity * delta_time;

                    if (ship_y + shipimage.Height >= ground_y)
                    {
                        ship_y = ground_y - shipimage.Height;
                        thrusting = false;

                        if (ship_velocity > 50)
                        {
                            crashed = true;
                            Raylib.PlaySound(crashSound);
                        }
                        else
                        {
                            landed = true;
                            Raylib.PlaySound(winSound);
                        }

                        ship_velocity = 0;
                    }
                }

                // Play engine audio while holding Space with fuel.
                if (thrusting)
                {
                    if (!Raylib.IsSoundPlaying(engineSound))
                    {
                        Raylib.PlaySound(engineSound);
                    }
                }
                else
                {
                    Raylib.StopSound(engineSound);
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);

                Raylib.DrawRectangle(
                    400 - shipimage.Width,
                    ground_y,
                    shipimage.Width * 2,
                    40,
                    Color.Gray
                );

                if (!crashed && !landed)
                {
                    float ship_bottom = ship_y + shipimage.Height;

                    Color lineColor = Color.Black;
                    if (ship_velocity > 50)
                    {
                        lineColor = Color.Black;
                    }

                    Raylib.DrawLine(
                        400, (int)ship_bottom,
                        400, ground_y,
                        lineColor
                    );
                }

                if (thrusting)
                {
                    float fireScale = 1.2f;
                    float fireX = ship_x + (shipimage.Width - fire.Width * fireScale) / 2f;
                    float fireY = (int)ship_y + shipimage.Height - 4;

                    Raylib.DrawTextureEx(
                        fire, new System.Numerics.Vector2(fireX, fireY),
                        0f, fireScale, Color.White);
                }

                if (crashed)
                {
                    // A red circle with a smaller orange circle inside.
                    int explosion_y = (int)ship_y + shipimage.Height / 2;

                    Raylib.DrawCircle(400, explosion_y, 45, Color.Red);
                    Raylib.DrawCircle(400, explosion_y, 25, Color.Orange);

                    Raylib.DrawText(
                        "You Crashed!", 320, 280, 24, Color.Red);
                }
                else
                {
                    Raylib.DrawTexture(
                        shipimage, ship_x, (int)ship_y, Color.White);
                }

                if (landed)
                {
                    Raylib.DrawText(
                        "You Landed Successfully!",
                        240, 280, 24, Color.Green);
                }

                Raylib.DrawText(
                    $"Velocity: {ship_velocity:F2}",
                    10, 10, 20, Color.White);

                Raylib.DrawText(
                    $"Fuel: {fuel:F0}",
                    10, 40, 20, Color.White);

                Raylib.DrawText(
                    "SPACE: engine   R: restart",
                    10, 70, 20, Color.White);

                Raylib.EndDrawing();
            }

            Raylib.UnloadTexture(fire);
            Raylib.UnloadTexture(shipimage);
            Raylib.UnloadSound(engineSound);
            Raylib.UnloadSound(crashSound);
            Raylib.UnloadSound(winSound);

            Raylib.CloseAudioDevice();
            Raylib.CloseWindow();
        }
    }
}
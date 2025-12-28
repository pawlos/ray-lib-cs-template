using Raylib_cs;

var helloWorld = "Hello, world!";
Raylib.InitWindow(800, 480, helloWorld);

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);
    int textSize = Raylib.MeasureText(helloWorld, 20);
    Raylib.DrawText(helloWorld, (800 - textSize)/2, (480 - 20)/2, 20, Color.Black);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();
using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace Lab01.Controllers;

public record TriangleInput(double Side1, double Side2, double Side3);

public sealed class TriangleController : Controller
{
    public IActionResult Info(TriangleInput input) => ForTriangle(input, t => t.Info());
    public IActionResult Area(TriangleInput input) => ForTriangle(input, t => Format(t.Area));
    public IActionResult Perimeter(TriangleInput input) => ForTriangle(input, t => Format(t.Perimeter));
    public IActionResult IsRightAngled(TriangleInput input) =>
        ForTriangle(input, t => Boolean(Close(Math.Pow(t.A / t.C, 2) + Math.Pow(t.B / t.C, 2), 1)));
    public IActionResult IsEquilateral(TriangleInput input) =>
        ForTriangle(input, t => Boolean(Close(t.A, t.B) && Close(t.B, t.C)));
    public IActionResult IsIsosceles(TriangleInput input) =>
        ForTriangle(input, t => Boolean(Close(t.A, t.B) || Close(t.B, t.C)));
    public IActionResult AreCongruent(TriangleInput tr1, TriangleInput tr2) =>
        Compare(tr1, tr2, (a, b) => Close(a.A, b.A) && Close(a.B, b.B) && Close(a.C, b.C));
    public IActionResult AreSimilar(TriangleInput tr1, TriangleInput tr2) => Compare(tr1, tr2, Similar);

    public IActionResult GreatestByPerimeter(TriangleInput[] tr) =>
        ForList(tr, triangles => triangles.MaxBy(t => t.Perimeter)!.Info());
    public IActionResult GreatesByPerimeter(TriangleInput[] tr) => GreatestByPerimeter(tr);
    public IActionResult GreatestByArea(TriangleInput[] tr) =>
        ForList(tr, triangles => triangles.MaxBy(t => t.Area)!.Info());

    public IActionResult PairwiseNonSimilar(TriangleInput[] tr) => ForList(tr, triangles =>
    {
        var selected = new List<Triangle>();
        foreach (var triangle in triangles)
        {
            if (!selected.Any(previous => Similar(previous, triangle)))
                selected.Add(triangle);
        }
        return string.Join("\n\n", selected.Select(t => t.Info()));
    });

    private IActionResult ForTriangle(TriangleInput input, Func<Triangle, string> display) =>
        ModelState.IsValid && Triangle.Create(input) is { } triangle
            ? Content(display(triangle), "text/plain")
            : InvalidTriangle();

    private IActionResult Compare(TriangleInput first, TriangleInput second, Func<Triangle, Triangle, bool> compare) =>
        ModelState.IsValid && Triangle.Create(first) is { } a && Triangle.Create(second) is { } b
            ? Content(Boolean(compare(a, b)), "text/plain")
            : InvalidTriangle();

    private IActionResult ForList(TriangleInput[] inputs, Func<Triangle[], string> display)
    {
        var triangles = inputs.Select(Triangle.Create).OfType<Triangle>().ToArray();
        return ModelState.IsValid && triangles.Length > 0 && triangles.Length == inputs.Length
            ? Content(display(triangles), "text/plain")
            : InvalidTriangle();
    }

    private static ContentResult InvalidTriangle() => new()
    {
        StatusCode = 400,
        ContentType = "text/html; charset=utf-8",
        Content = "<!doctype html><html lang='en'><title>Invalid triangle</title><h1>Invalid triangle</h1><p>Provide three positive finite sides that satisfy the triangle inequality.</p></html>"
    };

    private static bool Similar(Triangle a, Triangle b) => Close(a.A / a.C, b.A / b.C) && Close(a.B / a.C, b.B / b.C);
    private static bool Close(double first, double second) =>
        first == second || Math.Abs(first - second) < Math.Abs(first) * 0.00001;
    private static string Boolean(bool value) => value ? "true" : "false";
    private static string Format(double value) => value.ToString("G", CultureInfo.InvariantCulture);

    private sealed record Triangle(double A, double B, double C)
    {
        public static Triangle? Create(TriangleInput input)
        {
            double[] sides = [input.Side1, input.Side2, input.Side3];
            Array.Sort(sides);
            return sides[0] > 0 && double.IsFinite(sides[2]) && sides[0] > sides[2] - sides[1]
                ? new Triangle(sides[0], sides[1], sides[2])
                : null;
        }

        public double Perimeter => A + B + C;
        public double Area => Math.Sqrt((C + (B + A)) * (A - (C - B)) * (A + (C - B)) * (C + (B - A))) / 4;
        public string Info() => $"Triangle:\n({Format(A)}, {Format(B)}, {Format(C)})\nReduced:\n({Format(A / Perimeter)}, {Format(B / Perimeter)}, {Format(C / Perimeter)})\n\nArea = {Format(Area)}\nPerimeter = {Format(Perimeter)}";
    }
}

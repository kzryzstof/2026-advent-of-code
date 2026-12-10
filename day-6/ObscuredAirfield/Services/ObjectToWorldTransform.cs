using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public readonly record struct ObjectToWorldTransform(
    double A,
    double B,
    double C,
    double D,
    double E,
    double F)
{
    public static ObjectToWorldTransform Transform(
        Light[] knownLights)
    {
        /*
         *  1: X=1,Y=2 -> x=11,y=20 
         *  2: X=2,Y=0 -> X=10,Y=22
         *  3: X=0,Y=2 -> X=12,Y=20
         */
        double det = knownLights[0].ObjectCoordinates!.Value.X * (knownLights[1].ObjectCoordinates!.Value.Y - knownLights[2].ObjectCoordinates!.Value.Y) +
                     knownLights[1].ObjectCoordinates!.Value.X * (knownLights[2].ObjectCoordinates!.Value.Y - knownLights[0].ObjectCoordinates!.Value.Y) + 
                     knownLights[2].ObjectCoordinates!.Value.X * (knownLights[0].ObjectCoordinates!.Value.Y - knownLights[1].ObjectCoordinates!.Value.Y);

        if (det == 0)
            throw new ArgumentException("The three source points are collinear.");

        (double, double, double) Solve(double v1, double v2, double v3) => (
            (v1 * (knownLights[1].ObjectCoordinates!.Value.Y - knownLights[2].ObjectCoordinates!.Value.Y) + v2 * (knownLights[2].ObjectCoordinates!.Value.Y - knownLights[0].ObjectCoordinates!.Value.Y) + v3 * (knownLights[0].ObjectCoordinates!.Value.Y - knownLights[1].ObjectCoordinates!.Value.Y)) / det,
            (v1 * (knownLights[2].ObjectCoordinates!.Value.X - knownLights[1].ObjectCoordinates!.Value.X) + v2 * (knownLights[0].ObjectCoordinates!.Value.X - knownLights[2].ObjectCoordinates!.Value.X) + v3 * (knownLights[1].ObjectCoordinates!.Value.X - knownLights[0].ObjectCoordinates!.Value.X)) / det,
            (v1 * (knownLights[1].ObjectCoordinates!.Value.X * knownLights[2].ObjectCoordinates!.Value.Y - knownLights[2].ObjectCoordinates!.Value.X * knownLights[1].ObjectCoordinates!.Value.Y) + v2 * (knownLights[2].ObjectCoordinates!.Value.X * knownLights[0].ObjectCoordinates!.Value.Y - knownLights[0].ObjectCoordinates!.Value.X * knownLights[2].ObjectCoordinates!.Value.Y) + v3 * (knownLights[0].ObjectCoordinates!.Value.X * knownLights[1].ObjectCoordinates!.Value.Y - knownLights[1].ObjectCoordinates!.Value.X * knownLights[0].ObjectCoordinates!.Value.Y)) / det);

        var (a, b, c) = Solve(knownLights[0].WorldCoordinates!.Value.X, knownLights[1].WorldCoordinates!.Value.X, knownLights[2].WorldCoordinates!.Value.X);
        var (d, e, f) = Solve(knownLights[0].WorldCoordinates!.Value.Y, knownLights[1].WorldCoordinates!.Value.Y, knownLights[2].WorldCoordinates!.Value.Y);

        return new ObjectToWorldTransform(a, b, c, d, e, f);
    }

    public void SetWorldCoordinates(Light light)
    {
        light.WorldCoordinates = new Coordinates(
            (int)(A * light.ObjectCoordinates!.Value.X + B * light.ObjectCoordinates!.Value.Y + C),
            (int)(D * light.ObjectCoordinates!.Value.X + E * light.ObjectCoordinates!.Value.Y + F));
    }
}
using System.Diagnostics;
using Vector3DProcesses;
internal class Program
{
    static void Main(string[] args)
    {
        RunSphereSimulation();
    }

    static void RunSphereSimulation()
    {
        Console.WriteLine("Input test parameters for Sphere Plane collision simulation: ");
        Console.Write("Input the initial position of the sphere, use commas to seperate the numbers: ");
        var input = Console.ReadLine();
        Vector3D spherePos = ConvertStringToVector(input);

        Console.Write("Input the radius of the sphere: ");
        float sphereRad = float.Parse(Console.ReadLine());

        Console.Write("Input the normal of the plane: ");
        input = Console.ReadLine();
        Vector3D normal = ConvertStringToVector(input);

        Console.Write("Input a point on the plane: ");
        input = Console.ReadLine();
        Vector3D pointOnPlane = ConvertStringToVector(input);

        Console.Write("Input the velocity of the sphere: ");
        input = Console.ReadLine();
        Vector3D velocity = ConvertStringToVector(input);

        Console.Write("Input the rdesired timestep in seconds: ");
        float timeStep = float.Parse(Console.ReadLine());

        float t = 0;

        while (t < 10f)
        {
            if (IsSphereCollidingPlane(spherePos, sphereRad, pointOnPlane, normal) == true)
            {
                Console.WriteLine($"There sphere collided with the plane at position: {spherePos.PrintRect()}");
            }
            else Console.WriteLine("The sphere is not colliding with the plane");
            Console.WriteLine(spherePos.PrintRect());

            spherePos += velocity * timeStep;

            t += timeStep;
        }
    }

    static bool AreSpheresColliding(Vector3D pos1, float rad1, Vector3D pos2, float rad2)
    {
        float distanceSquared = (pos2 - pos1).GetMagSq();
        float radiiSquared = (rad1 + rad2) * (rad1 + rad2);

        if (distanceSquared <= radiiSquared)
        {
            return true;
        }
        else return false;
    }

    public static bool IsSphereCollidingPlane(Vector3D spherePos, float sphereRadius, Vector3D pointOnPlane, Vector3D planeNormal)
    {
        Vector3D S = new ();
        S.ClosestPointOnPlane(spherePos, pointOnPlane, planeNormal);

        Vector3D QS = spherePos - S;

        if (QS.GetMag() < sphereRadius) return true;
        else return false;
    }

    static Vector3D ConvertStringToVector(string input) //Need more defensive coding for < 3 inputs
    {
        input.Trim();
        string[] inputs = input.Split(',');

        float x = float.Parse(inputs[0]);
        float y = float.Parse(inputs[1]);
        float z = float.Parse(inputs[2]);
        return new Vector3D(x, y, z);
    }


}


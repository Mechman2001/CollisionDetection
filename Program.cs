using System.Diagnostics;
using Vector3DProcesses;
internal class Program
{
    static void Main(string[] args)
    {
        //RunSpherePlaneSimulation();
        RunCircleSphereSimulation();
    }

    static void RunCircleSphereSimulation()
    {
        Console.Write("Input the initial position of the first circle or sphere, use commas to separate the numbers: ");
        var input = Console.ReadLine();
        Vector3D pos1 = ConvertStringToVector(input);

        Console.Write("Input the radius of the first circle or sphere: ");
        float rad1 = float.Parse(Console.ReadLine());

        Console.Write("Input the initial position of the second circle or sphere, use commas to separate the numbers: ");
        input = Console.ReadLine();
        Vector3D pos2 = ConvertStringToVector(input);

        Console.Write("Input the radius of the second circle or sphere: ");
        float rad2 = float.Parse(Console.ReadLine());

        Console.Write("Input the velocity of the first circle or sphere: ");
        input = Console.ReadLine();
        Vector3D velocity1 = ConvertStringToVector(input);

        Console.Write("Input the velocity of the second circle or sphere: ");
        input = Console.ReadLine();
        Vector3D velocity2 = ConvertStringToVector(input);

        Console.Write("Input the desired time-step in seconds: ");
        float timeStep = float.Parse(Console.ReadLine());

        float t = 0;

        while (t < 10f)
        {
            if (AreSpheresColliding(pos1, rad1, pos2, rad2))
            {
                Console.WriteLine($"The objects collided.");
                break;
            }
            else Console.WriteLine("The objects are not colliding");
            Console.WriteLine($"Object 1 position: {pos1.PrintRect()}");
            Console.WriteLine($"Object 2 position: {pos2.PrintRect()}\n");
            

            pos1 += velocity1 * timeStep;
            pos2 += velocity2 * timeStep;

            t += timeStep;
        }
    }

    static void RunAABBSimulation()
    {

    }

    static void RunCircleLineSimulation()
    {

    }

    static void RunSpherePlaneSimulation()
    {
        Console.WriteLine("Input test parameters for Sphere Plane collision simulation: ");
        Console.Write("Input the initial position of the sphere, use commas to separate the numbers: ");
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

        Console.Write("Input the desired time-step in seconds: ");
        float timeStep = float.Parse(Console.ReadLine());

        float t = 0;

        while (t < 10f)
        {
            if (IsSphereCollidingPlane(spherePos, sphereRad, pointOnPlane, normal) == true)
            {
                Console.WriteLine($"There sphere collided with the plane at position: {spherePos.PrintRect()}");
                break;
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

    static bool AreBoxesColliding()
    {

    }

    public static bool IsCirlceCollidingLine()
    {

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


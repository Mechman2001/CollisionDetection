using Vector3DProcesses;
/* @author Keegan Graves
 * 
 * Class Program contains processes for running various 2D and 3D collision 
 * simulations utilizing user input, and various mathematical formulas.
 * 
 * AI Statement: A little AI was used to help troubleshoot issues with the AABBS simulation. Nothing beyond that.
 * */
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select desired simulation: ");
        Console.WriteLine("Type A for 3D AABB collision");
        Console.WriteLine("Type B for Sphere and Sphere collision");
        Console.WriteLine("Type C for Circle and Line collision");
        Console.WriteLine("Type D for Sphere and Plane collision");
        Console.Write(">");

        char choice = char.Parse(Console.ReadLine()); //Simulation chosen by the user

        switch (char.ToUpper(choice)) //Switch statement to choose which simulation the user wants to run
        {
            case 'A':
                RunAABBSimulation();
                break;

            case 'B':
                RunCircleSphereSimulation();
                break;

            case 'C':
                RunCircleLineSimulation();
                break;

            case 'D':
                RunSpherePlaneSimulation();
                break;

            default:
                Console.WriteLine("Unknown value entered, please enter A, B, C, or D");
                break;
        }
    }

    /*
     * RunCircleSphereSimulation is a method containing processes for running
     * and resolving collision between two spheres in 3D space or two circles
     * in 2D space. 
     * */
    static void RunCircleSphereSimulation()
    {
        Console.Write("Input the initial position of the first circle or sphere, use commas to separate the numbers: ");
        var input = Console.ReadLine();
        Vector3D pos1 = ConvertStringToVector(input); //First circle/sphere position measured in meters

        Console.Write("Input the radius of the first circle or sphere: ");
        float rad1 = float.Parse(Console.ReadLine()); //First circle/sphere radius measured in meters

        Console.Write("Input the initial position of the second circle or sphere, use commas to separate the numbers: ");
        input = Console.ReadLine();
        Vector3D pos2 = ConvertStringToVector(input); //Second circle/sphere position measured in meters

        Console.Write("Input the radius of the second circle or sphere: ");
        float rad2 = float.Parse(Console.ReadLine()); //Second circle/sphere radius measured in meters

        Console.Write("Input the velocity of the first circle or sphere: ");
        input = Console.ReadLine();
        Vector3D velocity1 = ConvertStringToVector(input); //Velocity of first circle/sphere measured in meters per second

        Console.Write("Input the velocity of the second circle or sphere: ");
        input = Console.ReadLine();
        Vector3D velocity2 = ConvertStringToVector(input); //Velocity of second circle/sphere measured in meters per second

        Console.Write("Input the desired time-step in seconds, simulation runs for 10 seconds: ");
        float timeStep = float.Parse(Console.ReadLine()); //Time step measured in seconds

        float t = 0;

        while (t < 10f) //While elapsed time is less than 10 seconds
        {
            if (AreSpheresColliding(pos1, rad1, pos2, rad2)) //Check if collision is happening
            {
                Console.WriteLine($"The objects collided.");
                break;
            }
            else Console.WriteLine("The objects are not colliding");
            Console.WriteLine($"Object 1 position: {pos1.PrintRect()}");
            Console.WriteLine($"Object 2 position: {pos2.PrintRect()}\n");


            pos1 += velocity1 * timeStep; //Forward Euler
            pos2 += velocity2 * timeStep;

            t += timeStep; //Increment time
        }
    }


    /*
    * RunAABBSimulation is a method containing processes for running and resolving
    * collision between axially alligned boxes in 2D or 3D space.
    * */
    static void RunAABBSimulation()
    {
        Console.WriteLine("Input test parameters for AABB collision simulation");
        Console.Write("Input the initial position of the first box, use commas to separate the numbers: ");
        var input = Console.ReadLine();
        Vector3D pos1 = ConvertStringToVector(input); //First box center position measured in meters

        Console.Write("Input the extent of the first box in each dimension (x,y,z): ");
        input = Console.ReadLine();
        Vector3D extent1 = ConvertStringToVector(input); //First box width, height, and depth measured in meters

        Console.Write("Input the initial position of the second box, use commas to separate the numbers: ");
        input = Console.ReadLine();
        Vector3D pos2 = ConvertStringToVector(input); //Second box center position measured in meters

        Console.Write("Input the extent of the second box in each dimension (x,y,z): ");
        input = Console.ReadLine();
        Vector3D extent2 = ConvertStringToVector(input); //Second box width, height, and depth measured in meters

        Console.Write("Input the velocity of the first box: ");
        input = Console.ReadLine();
        Vector3D velocity1 = ConvertStringToVector(input); //Velocity of first box measured in meters per second

        Console.Write("Input the velocity of the second box: ");
        input = Console.ReadLine();
        Vector3D velocity2 = ConvertStringToVector(input); //Velocity of second box measured in meters per second

        Console.Write("Input the desired time-step in seconds, simulation runs for 10 seconds: ");
        float timeStep = float.Parse(Console.ReadLine()); //Time step measured in seconds

        float t = 0;

        while (t < 10f) //While elapsed time is less than 10 seconds
        {
            if (AreBoxesColliding(pos1, extent1, pos2, extent2)) //Check if collision is happening
            {
                Console.WriteLine("The boxes collided.");
                break;
            }
            else Console.WriteLine("The boxes are not colliding");
            Console.WriteLine($"Box 1 position: {pos1.PrintRect()}");
            Console.WriteLine($"Box 2 position: {pos2.PrintRect()}\n");

            pos1 += velocity1 * timeStep; //Forward Euler
            pos2 += velocity2 * timeStep;

            t += timeStep; //Increment time
        }
    }

    /*
    * RunCircleLineSimulation is a method containing processes for running
    * and resolving collision between a circle and a line in 2D space.
    * */
    static void RunCircleLineSimulation()
    {
        Console.WriteLine("Input test parameters for Circle Line collision simulation");
        Console.Write("Input the initial position of the circle, use commas to separate the numbers: ");
        var input = Console.ReadLine();
        Vector3D circlePos = ConvertStringToVector(input); //Circle position measured in meters

        Console.Write("Input the radius of the circle: ");
        float circleRad = float.Parse(Console.ReadLine()); //Circle radius measured in meters

        Console.Write("Input the velocity of the circle: ");
        input = Console.ReadLine();
        Vector3D velocity = ConvertStringToVector(input); //Velocity of circle measured in meters per second

        Console.Write("Input the direction of the line: ");
        input = Console.ReadLine();
        Vector3D direction = ConvertStringToVector(input); //Direction vector of the line

        Console.Write("Input a point on the line: ");
        input = Console.ReadLine();
        Vector3D pointOnLine = ConvertStringToVector(input); //Point on the line measured in meters

        Console.Write("Input the coefficient of restitution: ");
        float coefficient = float.Parse(Console.ReadLine()); //Coefficient of restitution, 1 is a perfectly elastic bounce

        Console.Write("Input the desired time-step in seconds, simulation runs for 10 seconds: ");
        float timeStep = float.Parse(Console.ReadLine()); //Time step measured in seconds

        float t = 0;

        while (t < 10f) //While elapsed time is less than 10 seconds
        {
            if (IsCircleCollidingLine(circlePos, circleRad, direction, pointOnLine) == true) //Check if collision is happening
            {
                Console.WriteLine($"The circle collided with the line at position: {circlePos.PrintRect()}");

                Vector3D normal = new Vector3D(direction.GetY() * -1f, direction.GetX(), 0f); //Normal of the line, perpendicular to its direction

                velocity = HandleSphereCollisionVelocity(velocity, coefficient, normal); //Resolve collision by reflecting velocity
                Console.WriteLine($"Post collision velocity: {velocity.PrintRect()}");
                Console.WriteLine("normal" + normal.PrintRect());
                break;
            }
            else Console.WriteLine("The circle is not colliding with the line");
            Console.WriteLine(circlePos.PrintRect());

            circlePos += velocity * timeStep; //Forward Euler

            t += timeStep; //Increment time
        }
    }

    /*
    * RunSpherePlaneSimulation is a method containing processes for running
    * and resolving collision between a sphere and a plane in 3D space. The
    * plane is defined by three points input by the user.
    * */
    static void RunSpherePlaneSimulation()
    {
        Console.WriteLine("Input test parameters for Sphere Plane collision simulation");
        Console.Write("Input the initial position of the sphere, use commas to separate the numbers: ");
        var input = Console.ReadLine();
        Vector3D spherePos = ConvertStringToVector(input); //Sphere position measured in meters

        Console.Write("Input the radius of the sphere: ");
        float sphereRad = float.Parse(Console.ReadLine()); //Sphere radius measured in meters

        Console.Write("Input point one on the plane: ");
        input = Console.ReadLine();
        Vector3D pointOneOnPlane = ConvertStringToVector(input); //First point on the plane measured in meters

        Console.Write("Input point two on the plane: ");
        input = Console.ReadLine();
        Vector3D pointTwoOnPlane = ConvertStringToVector(input); //Second point on the plane measured in meters

        Console.Write("Input point three on the plane: ");
        input = Console.ReadLine();
        Vector3D pointThreeOnPlane = ConvertStringToVector(input); //Third point on the plane measured in meters

        Console.Write("Input the velocity of the sphere: ");
        input = Console.ReadLine();
        Vector3D velocity = ConvertStringToVector(input); //Velocity of sphere measured in meters per second

        Console.Write("Input the coefficient of restitution: ");
        float coefficient = float.Parse(Console.ReadLine()); //Coefficient of restitution, 1 is a perfectly elastic bounce

        Console.Write("Input the desired time-step in seconds, simulation runs for 10 seconds: ");
        float timeStep = float.Parse(Console.ReadLine()); //Time step measured in seconds

        float t = 0;

        Vector3D normal = GetPlaneNormal(pointOneOnPlane, pointTwoOnPlane, pointThreeOnPlane); //Normal of the plane found from the three points

        while (t < 10f)
        {
            if (IsSphereCollidingPlane(spherePos, sphereRad, pointOneOnPlane, normal) == true) //Check if collision is happening
            {
                Console.WriteLine($"The sphere collided with the plane at position: {spherePos.PrintRect()}");
                velocity = HandleSphereCollisionVelocity(velocity, coefficient, normal); //Resolve collision by reflecting velocity
                Console.WriteLine($"Post collision velocity: {velocity.PrintRect()}");
                Console.WriteLine("normal" + normal.PrintRect());
                Console.WriteLine("sphere pos:" + spherePos.PrintRect());
                break;
            }
            else Console.WriteLine("The sphere is not colliding with the plane");

            Console.WriteLine(spherePos.PrintRect());

            spherePos += velocity * timeStep; //Forward Euler

            t += timeStep; //Increment time
        }
    }

    /*
    * AreSpheresColliding is a method that checks if two spheres in 3D space
    * or two circles in 2D space are colliding. Returns true if the
    * objects are touching or overlapping.
    * */
    static bool AreSpheresColliding(Vector3D pos1, float rad1, Vector3D pos2, float rad2)
    {
        float distanceSquared = (pos2 - pos1).GetMagSq(); //Squared distance between the centers
        float radiiSquared = (rad1 + rad2) * (rad1 + rad2); //Squared sum of the radii

        if (distanceSquared <= radiiSquared) //Colliding if the distance is less than or equal to the sum of the radii
        {
            return true;
        }
        else return false;
    }

    static bool AreBoxesColliding(Vector3D pos1, Vector3D extent1, Vector3D pos2, Vector3D extent2)
    {
        bool overlapX = MathF.Abs(pos1.GetX() - pos2.GetX()) <= (extent1.GetX() + extent2.GetX()) / 2f; //Overlap on the x axis
        bool overlapY = MathF.Abs(pos1.GetY() - pos2.GetY()) <= (extent1.GetY() + extent2.GetY()) / 2f; //Overlap on the y axis
        bool overlapZ = MathF.Abs(pos1.GetZ() - pos2.GetZ()) <= (extent1.GetZ() + extent2.GetZ()) / 2f; //Overlap on the z axis

        if (overlapX && overlapY && overlapZ) //Colliding if the distance is less than or equal to the sum of the radii
        {
            return true;
        }
        else return false;
    }

    /*
    * IsCircleCollidingLine is a method that checks if a circle is colliding
    * with a line in 2D space. It finds the closest point on the line to the
    * center of the circle and compares the distance to that point against
    * the radius. Returns true if the circle overlaps the line.
    * */
    public static bool IsCircleCollidingLine(Vector3D circlePos, float circleRad, Vector3D direction, Vector3D pointOnLine)
    {
        Vector3D S = Vector3D.SetToClosestPointOnLine(circlePos, pointOnLine, direction); //Closest point on the line to the circle center

        Vector3D QS = S - circlePos; //Vector from the circle center to the closest point

        if (QS.GetMag() < circleRad) return true; //Colliding if the distance to the line is less than the radius
        else return false;
    }

    /*
    * IsSphereCollidingPlane is a method that checks if a sphere is colliding
    * with a plane in 3D space. It finds the closest point on the plane to the
    * center of the sphere and compares the distance to that point against
    * the radius. Returns true if the sphere overlaps the plane.
    * */
    public static bool IsSphereCollidingPlane(Vector3D spherePos, float sphereRadius, Vector3D pointOnPlane, Vector3D planeNormal)
    {
        Vector3D S = Vector3D.SetToClosestPointOnPlane(spherePos, pointOnPlane, planeNormal); //Closest point on the plane to the sphere center

        Vector3D QS = S - spherePos; //Vector from the sphere center to the closest point

        if (QS.GetMag() < sphereRadius) return true; //Colliding if the distance to the plane is less than the radius
        else return false;
    }


    /*
    * ConvertStringToVector is a method that converts a string of comma
    * separated numbers into a Vector3D. If only two numbers are given, the
    * z component is set to 0 so 2D vectors can be created.
    * */
    static Vector3D ConvertStringToVector(string input)
    {
        input = input.Trim();
        string[] inputs = input.Split(','); //Separate the string into its individual numbers

        float x = float.Parse(inputs[0]);
        float y = float.Parse(inputs[1]);
        float z;
        try //Try-catch statement to make 2D vectors correctly
        {
            z = float.Parse(inputs[2]);
        }
        catch
        {
            z = 0f;
        }
        return new Vector3D(x, y, z);
    }

    /*
    * GetPlaneNormal is a method that finds the normal of a plane given three
    * points on that plane. It takes the cross product of two vectors 
    * in the plane. The returned normal is not normalized.
    * */
    static Vector3D GetPlaneNormal(Vector3D p1, Vector3D p2, Vector3D p3)
    {
        Vector3D u = p2 - p1; //Vector from point one to point two
        Vector3D v = p3 - p1; // Vector from point one to point three

        Vector3D normal = Vector3D.CrossProductComponent(u, v); //Cross product is perpendicular to both vectors
        return normal;
    }


    /*
    * HandleSphereCollisionVelocity is a method that resolves a collision
    * between a sphere or circle and a surface by calculating the velocity
    * after impact. The normal is normalized first, then the component of
    * the velocity along the normal is reversed and scaled by the coefficient
    * of restitution. Returns the post collision velocity.
    * */
    static Vector3D HandleSphereCollisionVelocity(Vector3D initVelocity, float coefficient, Vector3D normal)
    {
        float mag = normal.GetMag(); //Magnitude of the normal
        mag = 1 / mag;
        normal *= mag; //Normalize the normal

        float dot = Vector3D.DotProduct(initVelocity, normal); //Component of the velocity along the normal

        return initVelocity - ((1f + coefficient) * dot * normal);
    }
}


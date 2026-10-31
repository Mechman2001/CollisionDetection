
namespace Vector3DProcesses
{
    [System.Serializable]
    public class Vector3D
    {
        #region Private Variables
        float x, y, z;
        //float w;

        #endregion

        #region Constructors
        public Vector3D() //Constructor that sets all components to 0
        {
            x = 0;
            y = 0;
            z = 0;
            //w = 1;
        }
        public Vector3D(Vector3D v) //Constructor that creates a copy of the supplied Vector3D v
        {
            x = v.x;
            y = v.y;
            z = v.z;
        }
        public Vector3D(float a, float b, float c) //Constructor that sets the x, y, and z components to supplied values.
        {
            x = a;
            y = b;
            z = c;
        }

        #endregion

        #region Setters

        public void SetRectGivenRect(float a, float b) //2D Rectangular Component Setter
        {
            x = a;
            y = b;
        }
        public void SetRectGivenRect(float a, float b, float c) //3D Rectangular Component Setter
        {
            x = a;
            y = b;
            z = c;
        }
        public void SetRectGivenPolar(float magnitude, float heading)
        {
            heading = DegreesToRadians(heading);

            x = magnitude * (float)(Math.Cos(heading));
            y = magnitude * (float)(Math.Sin(heading));
        }
        public void SetRectGivenMagHeadPitch(float magnitude, float heading, float pitch)
        {
            heading = DegreesToRadians(heading);
            pitch = DegreesToRadians(pitch);

            x = magnitude * (float)Math.Cos(pitch) * (float)Math.Cos(heading);
            y = magnitude * (float)Math.Cos(pitch) * (float)Math.Sin(heading);
            z = magnitude * (float)Math.Sin(pitch);
        }

        #endregion

        #region Printers

        public string PrintRect() //Returns the vector as a string, truncated to 2 decimal positions
        {
            string s = ($"({x:N2}, {y:N2}, {z:N2})");
            return s;
        }
        public string PrintMag() //Returns the magnitude squared as a string
        {
            float n = MathF.Sqrt(x * x + y * y + z * z);
            return n.ToString();
        }

        public string PrintPolar()
        {
            string polarForm = ($"{GetMag()}@{GetHeading()} degrees");
            return polarForm;
        }

        #endregion

        #region Getters

        public float GetMag() //Gets the magnitude of the Vector
        {
            float n = MathF.Sqrt(x * x + y * y + z * z);
            return n;
        }
        public float GetMagSq() //Gets the magnitude squared of the vector
        {
            float n = x * x + y * y + z * z;
            return n;
        }

        //Getters
        public float GetX()
        {
            return x;
        }
        public float GetY()
        {
            return y;
        }
        public float GetZ()
        {
            return z;
        }

        public float GetPitch()
        {
            float P;
            if (GetMag() == 0)
            {
                P = 0;
            }
            else
            {
                P = (float)Math.Asin(z / GetMag());
                P = RadiansToDegrees(P);
            }

            return P;
        }

        public float GetHeading()
        {
            float H;
            float value = (float)Math.Sqrt(x * x + y * y);
            if (value == 0)
            {
                H = 0;
            }
            else
            {
                value = x / value;
                H = (float)Math.Acos(value);
                H = RadiansToDegrees(H);

                if (y < 0)
                {
                    H = 360 - H;
                }
            }
            return H;
        }

        #endregion

        #region Overloaded Operators
        public static Vector3D operator +(Vector3D a, Vector3D b) //This will overload the + operator to add two vectors
        {
            Vector3D sum = new Vector3D();
            sum.SetRectGivenRect(a.GetX() + b.GetX(), a.GetY() + b.GetY(), a.GetZ() + b.GetZ());
            return sum;
        }

        public static Vector3D operator -(Vector3D a, Vector3D b) //This will overload the - operator to subtract two vectors
        {
            Vector3D v = new Vector3D();
            v.x = a.GetX() - b.GetX();
            v.y = a.GetY() - b.GetY();
            v.z = a.GetZ() - b.GetZ();
            return v;
        }
        public static Vector3D operator *(float scalar, Vector3D a) //This will overload the * operator to multiply a scalar and a vector
        {
            Vector3D v = new Vector3D();
            v.x = scalar * a.GetX();
            v.y = scalar * a.GetY();
            v.z = scalar * a.GetZ();
            return v;
        }

        public static Vector3D operator *(Vector3D a, float scalar) //This will overload the * operator to multiply a scalar and a vector
        {
            Vector3D v = new Vector3D();
            v.x = scalar * a.GetX();
            v.y = scalar * a.GetY();
            v.z = scalar * a.GetZ();
            return v;
        }

        public static Vector3D operator ~(Vector3D v) //This will overload the ~ operator to normalize a vector
        {
            float m = v.GetMag();
            if (m == 0f) //Account for division by zero
            {
                v.SetRectGivenRect(0f, 0f, 0f);
            }
            else
            {
                float n = 1f / m;

                v.x *= n;
                v.y *= n;
                v.z *= n;
            }
            return v;
        }
        #endregion

        #region processes

        float DegreesToRadians(float input) //Converts degrees to radians
        {
            input *= ((float)Math.PI / 180f);
            return input;
        }

        float RadiansToDegrees(float input) //Converts radians to degrees
        {
            input *= (180f / (float)Math.PI);
            return input;
        }

        public static float DotProduct(Vector3D a, Vector3D b) //Calculates the dot product of 2 vectors
        {
            float dotProd = (a.x * b.x) + (a.y + b.y) + (a.z * b.z);
            return dotProd;
        }

        static float CalcTheta(Vector3D a, Vector3D b) //Returns IN RADIANS
        {
            float theta = ((DotProduct(a, b)) * (1 / (a.GetMag() * b.GetMag())));
            return theta;
        }

        public static Vector3D GetParallelProj(Vector3D u, Vector3D v) //Gets the parallel projection of vector u onto vector v
        {
            float value = DotProduct(u, v);
            value /= v.GetMagSq();
            return new Vector3D(value * v.GetX(), value * v.GetY(), value * v.GetZ());

        }

        public static Vector3D GetPerpProj(Vector3D u, Vector3D v) //Gets the perpendicular projection of vector u onto vector v
        {
            return u - GetParallelProj(u, v);
        }

        public static Vector3D CrossProductComponent(Vector3D u, Vector3D v) //Returns the cross product of vectors U and V
        {
            float x = u.y * v.z - u.z * v.y;
            float y = u.z * v.x - u.x * v.z;
            float z = u.x * v.y - u.y * v.x;
            return new Vector3D(x, y, z);
        }

        public static Vector3D SetToClosestPointOnLine(Vector3D Q, Vector3D P, Vector3D d) //Returns the closest point on line d to the position vector Q
        {
            Vector3D PQ = Q - P;
            return new Vector3D(P + GetParallelProj(PQ, d));
        }

        public static Vector3D SetToClosestPointOnPlane(Vector3D Q, Vector3D P, Vector3D n) //Returns the closest point on a plane with normal n to the position vector Q
        {
            Vector3D PQ = Q - P;
            return new Vector3D(Q - GetParallelProj(PQ, n));
        }

        #endregion

    } // end class Vector3D

} // end namespace

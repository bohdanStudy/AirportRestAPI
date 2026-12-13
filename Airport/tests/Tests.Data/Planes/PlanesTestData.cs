using Domain.Planes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.Data.Planes
{
    public static class PlanesTestData
    {
        public static Plane FirstTestPlane()
        {
            return Plane.New(PlaneId.New(), "737-800", "UR-AAA", 2015, 189, "Boeing");
        }

        public static Plane SecondTestPlane()
        {
            return Plane.New(PlaneId.New(), "A320", "UR-BBB", 2018, 180, "Airbus");
        }
    }
}

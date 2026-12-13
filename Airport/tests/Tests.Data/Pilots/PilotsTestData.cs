using Domain.Pilots;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.Data.Pilots
{
    public static class PilotsTestData
    {
        public static Pilot FirstTestPilot()
        {
            return Pilot.New(PilotId.New(), "First Test Pilot", "LIC-001");
        }

        public static Pilot SecondTestPilot()
        {
            return Pilot.New(PilotId.New(), "Second Test Pilot", "LIC-002");
        }

        public static Pilot ThirdTestPilot()
        {
            return Pilot.New(PilotId.New(), "Third Test Pilot", "LIC-003");
        }
    }
}

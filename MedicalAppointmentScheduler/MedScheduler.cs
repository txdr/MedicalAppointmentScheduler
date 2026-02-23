using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalAppointmentScheduler
{

    public class DoubleBookingException : Exception
    {

        public DoubleBookingException(string message) : base(message)
        {

        }
    }

    public class InvalidAppointmentTimeException : Exception
    {
        public InvalidAppointmentTimeException(string message) : base(message)
        {

        }
    }
}

using System;
using BabyQueen.Infrastructure;
using Google.FlatBuffers;
using BabyQueen.CAL.FBS;

namespace BabyQueen.CAL
{
    public class Patient : BabyQueenSerializableBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? Dob { get; set; }
        public string BloodGroup { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var idOffset = builder.CreateString(Id.ToString());
            var nameOffset = builder.CreateString(Name ?? "");
            var phoneOffset = builder.CreateString(Phone ?? "");
            var genderOffset = builder.CreateString(Gender ?? "");
            var dobOffset = builder.CreateString(Dob?.ToString() ?? "");
            var bgOffset = builder.CreateString(BloodGroup ?? "");

            BabyQueen.CAL.FBS.Patient.StartPatient(builder);
            BabyQueen.CAL.FBS.Patient.AddId(builder, idOffset);
            BabyQueen.CAL.FBS.Patient.AddName(builder, nameOffset);
            BabyQueen.CAL.FBS.Patient.AddPhone(builder, phoneOffset);
            BabyQueen.CAL.FBS.Patient.AddGender(builder, genderOffset);
            BabyQueen.CAL.FBS.Patient.AddDob(builder, dobOffset);
            BabyQueen.CAL.FBS.Patient.AddBloodGroup(builder, bgOffset);
            
            var offset = BabyQueen.CAL.FBS.Patient.EndPatient(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }

    public class Doctor : BabyQueenSerializableBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var idOffset = builder.CreateString(Id.ToString());
            var nameOffset = builder.CreateString(Name ?? "");
            var specOffset = builder.CreateString(Specialization ?? "");

            BabyQueen.CAL.FBS.Doctor.StartDoctor(builder);
            BabyQueen.CAL.FBS.Doctor.AddId(builder, idOffset);
            BabyQueen.CAL.FBS.Doctor.AddName(builder, nameOffset);
            BabyQueen.CAL.FBS.Doctor.AddSpecialization(builder, specOffset);
            
            var offset = BabyQueen.CAL.FBS.Doctor.EndDoctor(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }

    public class Appointment : BabyQueenSerializableBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Scheduled";

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var idOffset = builder.CreateString(Id.ToString());
            var pIdOffset = builder.CreateString(PatientId.ToString());
            var dIdOffset = builder.CreateString(DoctorId.ToString());
            var dateOffset = builder.CreateString(AppointmentDate.ToString());
            var statusOffset = builder.CreateString(Status ?? "");

            BabyQueen.CAL.FBS.Appointment.StartAppointment(builder);
            BabyQueen.CAL.FBS.Appointment.AddId(builder, idOffset);
            BabyQueen.CAL.FBS.Appointment.AddPatientId(builder, pIdOffset);
            BabyQueen.CAL.FBS.Appointment.AddDoctorId(builder, dIdOffset);
            BabyQueen.CAL.FBS.Appointment.AddAppointmentDate(builder, dateOffset);
            BabyQueen.CAL.FBS.Appointment.AddStatus(builder, statusOffset);
            
            var offset = BabyQueen.CAL.FBS.Appointment.EndAppointment(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }
}

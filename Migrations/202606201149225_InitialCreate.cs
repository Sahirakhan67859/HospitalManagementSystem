namespace HospitalManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Admissions",
                c => new
                    {
                        AdmissionID = c.Int(nullable: false, identity: true),
                        PatientID = c.Int(nullable: false),
                        DoctorID = c.Int(nullable: false),
                        BedID = c.Int(nullable: false),
                        AdmissionDate = c.DateTime(nullable: false),
                        DischargeDate = c.DateTime(),
                        AdmissionSource = c.String(),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.AdmissionID);
            
            CreateTable(
                "dbo.Beds",
                c => new
                    {
                        BedID = c.Int(nullable: false, identity: true),
                        WardName = c.String(),
                        BedNumber = c.Int(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.BedID);
            
            CreateTable(
                "dbo.Doctors",
                c => new
                    {
                        DoctorID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Specialization = c.String(),
                        AssignedWard = c.String(),
                        AvailabilityStatus = c.String(),
                        Schedule = c.String(),
                    })
                .PrimaryKey(t => t.DoctorID);
            
            CreateTable(
                "dbo.Patients",
                c => new
                    {
                        PatientID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Age = c.Int(nullable: false),
                        Gender = c.String(),
                        ContactNumber = c.String(),
                        Address = c.String(),
                        MedicalHistory = c.String(),
                    })
                .PrimaryKey(t => t.PatientID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Patients");
            DropTable("dbo.Doctors");
            DropTable("dbo.Beds");
            DropTable("dbo.Admissions");
        }
    }
}

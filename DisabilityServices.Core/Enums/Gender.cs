using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Enums
{
    public enum Gender
    {
        Male,
        Female,
        Other,
        PreferNotToSay
    }

    /// <summary>
    /// Race/Ethnicity classification for demographic purposes
    /// Based on South African demographic classifications
    /// </summary>
    public enum Race
    {
        Black = 0,
        White = 1,
        Coloured = 2,
        Indian = 3,
        Asian = 4,
        Other = 5
    }

    /// <summary>
    /// Highest educational qualification/level
    /// Based on South African education and qualification levels
    /// </summary>
    public enum Qualification
    {
        NoFormalEducation = 0,            // No schooling
        PreSchool = 1,                    // Early Childhood Development
        Grade7 = 2,                       // Completed Primary School
        Grade9 = 3,                       // General Education Certificate (GETC)
        Grade11 = 4,                      // Incomplete National Senior Certificate
        NationalSeniorCertificate = 5,    // Grade 12 / Matric (NQF Level 4)
        HigherCertificate = 6,            // NQF Level 5
        NationalDiploma = 7,              // NQF Level 6
        AdvancedDiploma = 8,              // Optional between Diploma and Degree
        BachelorsDegree = 9,              // NQF Level 7
        HonoursDegree = 10,               // NQF Level 8
        MastersDegree = 11,               // NQF Level 9
        Doctorate = 12,                   // NQF Level 10
        Other = 13                        // Unspecified / foreign / professional designation
    }

}

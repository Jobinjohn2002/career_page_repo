using CareerPage.Core.Entities;

namespace CareerPage.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Jobs.Any())
            {
                return; // DB has been seeded
            }

            var jobs = new Job[]
            {
                new Job
                {
                    Title = "Physical Therapist",
                    Location = "US-NJ-Atlantic Highlands",
                    JobFunction = "Rehabilitation",
                    PostingDate = new DateTime(2025, 10, 12),
                    Description = "The CareOne at Middletown's mission is to define excellence within the health care community. We are dedicated to Maximizing Patient Outcomes.",
                    Responsibilities = "Provides and directs resident/resident rehabilitation care. Evaluates residents/resident needs and establishes effective treatment plans.",
                    Qualifications = "Master's Degree in Physical Therapy. Current and Active Physical Therapist license within the state of operations."
                },
                new Job
                {
                    Title = "Licensed Practical Nurse",
                    Location = "Paramus, NJ, United States",
                    JobFunction = "Nursing",
                    PostingDate = new DateTime(2025, 10, 12),
                    Description = "Join our dedicated team of nursing professionals. Provide top-quality care to our residents.",
                    Responsibilities = "Administer medications, monitor patient vital signs, and provide daily care.",
                    Qualifications = "Valid LPN license in New Jersey. Experience in a long-term care facility preferred."
                },
                new Job
                {
                    Title = "Housekeeper",
                    Location = "Parsippany-Troy Hills Township, NJ, United States",
                    JobFunction = "Facilities",
                    PostingDate = new DateTime(2025, 10, 12),
                    Description = "Maintain a clean and safe environment for our residents and staff.",
                    Responsibilities = "Perform daily cleaning tasks, including dusting, mopping, and sanitizing.",
                    Qualifications = "Previous housekeeping experience is a plus. Strong attention to detail."
                },
                new Job
                {
                    Title = "Certified Nursing Assistant",
                    Location = "Parsippany-Troy Hills Township, NJ, United States",
                    JobFunction = "Nursing",
                    PostingDate = new DateTime(2025, 10, 12),
                    Description = "Assist residents with daily living activities and provide compassionate care.",
                    Responsibilities = "Help with bathing, dressing, and eating. Record patient information.",
                    Qualifications = "Valid CNA certification in New Jersey. Excellent communication skills."
                },
                new Job
                {
                    Title = "RN Shift Supervisor",
                    Location = "Parsippany-Troy Hills Township, NJ, United States",
                    JobFunction = "Nursing",
                    PostingDate = new DateTime(2025, 10, 12),
                    Description = "Lead a team of nursing staff to ensure the highest standards of care.",
                    Responsibilities = "Supervise LPNs and CNAs, manage shift schedules, and handle patient concerns.",
                    Qualifications = "Valid RN license in New Jersey. Minimum 2 years of supervisory experience."
                },
                new Job { Title = "Dietary Aide", Location = "Wayne, NJ, United States", JobFunction = "Dietary", PostingDate = new DateTime(2025, 10, 12), Description = "Assist in the preparation and serving of meals to residents.", Responsibilities = "Prepare food, serve meals, and clean kitchen areas.", Qualifications = "Food handler's permit preferred." },
                new Job { Title = "Occupational Therapist", Location = "Middletown, NJ, United States", JobFunction = "Rehabilitation", PostingDate = new DateTime(2025, 12, 17), Description = "Help residents regain independence in their daily activities.", Responsibilities = "Develop treatment plans, conduct therapy sessions.", Qualifications = "Master's Degree in Occupational Therapy and state license." },
                new Job { Title = "Social Worker", Location = "Marlton, NJ, United States", JobFunction = "Social Services", PostingDate = new DateTime(2025, 11, 10), Description = "Provide support and resources to residents and their families.", Responsibilities = "Conduct assessments, provide counseling, and coordinate services.", Qualifications = "MSW and state licensure required." },
                new Job { Title = "Admissions Coordinator", Location = "Morristown, NJ, United States", JobFunction = "Administration", PostingDate = new DateTime(2025, 11, 14), Description = "Manage the resident admissions process from inquiry to move-in.", Responsibilities = "Handle inquiries, conduct tours, and complete admission paperwork.", Qualifications = "Experience in healthcare admissions preferred." },
                new Job { Title = "Maintenance Technician", Location = "Weymouth, MA, United States", JobFunction = "Facilities", PostingDate = new DateTime(2025, 10, 28), Description = "Ensure the facility is safe, functional, and well-maintained.", Responsibilities = "Perform routine maintenance, repairs, and inspections.", Qualifications = "Experience in plumbing, electrical, and HVAC systems." },
                new Job { Title = "Activities Director", Location = "Wall Township, NJ, United States", JobFunction = "Activities", PostingDate = new DateTime(2025, 10, 15), Description = "Plan and implement engaging activities for residents.", Responsibilities = "Create a monthly activity calendar, lead group activities.", Qualifications = "Certification as an Activities Director is a plus." },
                new Job { Title = "Medical Records Clerk", Location = "Holyoke, MA, United States", JobFunction = "Administration", PostingDate = new DateTime(2025, 10, 12), Description = "Maintain accurate and confidential patient medical records.", Responsibilities = "Organize and file records, ensure compliance with regulations.", Qualifications = "Experience with EMR systems and HIPAA." },
                new Job { Title = "Receptionist", Location = "Wayne, NJ, United States", JobFunction = "Administration", PostingDate = new DateTime(2025, 9, 20), Description = "Be the first point of contact for our facility.", Responsibilities = "Answer phones, greet visitors, and provide information.", Qualifications = "Excellent customer service and communication skills." },
                new Job { Title = "Speech-Language Pathologist", Location = "Paramus, NJ, United States", JobFunction = "Rehabilitation", PostingDate = new DateTime(2025, 9, 15), Description = "Assess and treat residents with communication and swallowing disorders.", Responsibilities = "Develop and implement individualized treatment plans.", Qualifications = "Master's degree and CCC-SLP certification." },
                new Job { Title = "Business Office Manager", Location = "Marlton, NJ, United States", JobFunction = "Administration", PostingDate = new DateTime(2025, 9, 10), Description = "Oversee the financial operations of the facility.", Responsibilities = "Manage billing, payroll, and accounts payable/receivable.", Qualifications = "Experience in healthcare finance or accounting." },
                new Job { Title = "Staff Development Coordinator", Location = "Morristown, NJ, United States", JobFunction = "Nursing", PostingDate = new DateTime(2025, 9, 5), Description = "Plan and conduct training for all facility staff.", Responsibilities = "Assess training needs, develop curriculum, and maintain records.", Qualifications = "RN license with experience in education or staff development." },
                new Job { Title = "Marketing Liaison", Location = "Middletown, NJ, United States", JobFunction = "Marketing", PostingDate = new DateTime(2025, 9, 1), Description = "Build relationships with hospitals and community partners.", Responsibilities = "Generate referrals and manage the facility's public relations.", Qualifications = "Experience in healthcare marketing or sales." }
            };

            foreach (Job j in jobs)
            {
                context.Jobs.Add(j);
            }
            context.SaveChanges();
        }
    }
}
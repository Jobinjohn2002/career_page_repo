-- Drop tables if they exist to ensure a clean slate
DROP TABLE IF EXISTS "VerificationCodes";
DROP TABLE IF EXISTS "Jobs";
DROP TABLE IF EXISTS "Candidates";

-- Create Candidates Table
CREATE TABLE "Candidates" (
    "Id" SERIAL PRIMARY KEY,
    "Email" VARCHAR(255) NOT NULL UNIQUE,
    "FirstName" VARCHAR(100),
    "LastName" VARCHAR(100),
    "MiddleName" VARCHAR(100),
    "PhoneNumber" VARCHAR(20),
    "AddressLine1" VARCHAR(255),
    "AddressLine2" VARCHAR(255),
    "City" VARCHAR(100),
    "State" VARCHAR(100),
    "ZipCode" VARCHAR(20),
    "Country" VARCHAR(100)
);

-- Create Jobs Table
CREATE TABLE "Jobs" (
    "Id" SERIAL PRIMARY KEY,
    "Title" VARCHAR(255) NOT NULL,
    "Location" VARCHAR(255) NOT NULL,
    "JobFunction" VARCHAR(100) NOT NULL,
    "PostingDate" TIMESTAMP NOT NULL,
    "Description" TEXT NOT NULL,
    "Responsibilities" TEXT NOT NULL,
    "Qualifications" TEXT NOT NULL
);

-- Create VerificationCodes Table
CREATE TABLE "VerificationCodes" (
    "Id" SERIAL PRIMARY KEY,
    "Email" VARCHAR(255) NOT NULL,
    "Code" VARCHAR(10) NOT NULL,
    "ExpiryDate" TIMESTAMP NOT NULL,
    "IsUsed" BOOLEAN NOT NULL DEFAULT FALSE
);

-- Seed Data for Jobs Table
INSERT INTO "Jobs" ("Title", "Location", "JobFunction", "PostingDate", "Description", "Responsibilities", "Qualifications") VALUES
('Physical Therapist', 'US-NJ-Atlantic Highlands', 'Rehabilitation', '2025-10-12', 'The CareOne at Middletown''s mission is to define excellence within the health care community. We are dedicated to Maximizing Patient Outcomes.', 'Provides and directs resident/resident rehabilitation care. Evaluates residents/resident needs and establishes effective treatment plans.', 'Master''s Degree in Physical Therapy. Current and Active Physical Therapist license within the state of operations.'),
('Licensed Practical Nurse', 'Paramus, NJ, United States', 'Nursing', '2025-10-12', 'Join our dedicated team of nursing professionals. Provide top-quality care to our residents.', 'Administer medications, monitor patient vital signs, and provide daily care.', 'Valid LPN license in New Jersey. Experience in a long-term care facility preferred.'),
('Housekeeper', 'Parsippany-Troy Hills Township, NJ, United States', 'Facilities', '2025-10-12', 'Maintain a clean and safe environment for our residents and staff.', 'Perform daily cleaning tasks, including dusting, mopping, and sanitizing.', 'Previous housekeeping experience is a plus. Strong attention to detail.'),
('Certified Nursing Assistant', 'Parsippany-Troy Hills Township, NJ, United States', 'Nursing', '2025-10-12', 'Assist residents with daily living activities and provide compassionate care.', 'Help with bathing, dressing, and eating. Record patient information.', 'Valid CNA certification in New Jersey. Excellent communication skills.'),
('RN Shift Supervisor', 'Parsippany-Troy Hills Township, NJ, United States', 'Nursing', '2025-10-12', 'Lead a team of nursing staff to ensure the highest standards of care.', 'Supervise LPNs and CNAs, manage shift schedules, and handle patient concerns.', 'Valid RN license in New Jersey. Minimum 2 years of supervisory experience.'),
('Dietary Aide', 'Wayne, NJ, United States', 'Dietary', '2025-10-12', 'Assist in the preparation and serving of meals to residents.', 'Prepare food, serve meals, and clean kitchen areas.', 'Food handler''s permit preferred.'),
('Occupational Therapist', 'Middletown, NJ, United States', 'Rehabilitation', '2025-12-17', 'Help residents regain independence in their daily activities.', 'Develop treatment plans, conduct therapy sessions.', 'Master''s Degree in Occupational Therapy and state license.'),
('Social Worker', 'Marlton, NJ, United States', 'Social Services', '2025-11-10', 'Provide support and resources to residents and their families.', 'Conduct assessments, provide counseling, and coordinate services.', 'MSW and state licensure required.'),
('Admissions Coordinator', 'Morristown, NJ, United States', 'Administration', '2025-11-14', 'Manage the resident admissions process from inquiry to move-in.', 'Handle inquiries, conduct tours, and complete admission paperwork.', 'Experience in healthcare admissions preferred.'),
('Maintenance Technician', 'Weymouth, MA, United States', 'Facilities', '2025-10-28', 'Ensure the facility is safe, functional, and well-maintained.', 'Perform routine maintenance, repairs, and inspections.', 'Experience in plumbing, electrical, and HVAC systems.'),
('Activities Director', 'Wall Township, NJ, United States', 'Activities', '2025-10-15', 'Plan and implement engaging activities for residents.', 'Create a monthly activity calendar, lead group activities.', 'Certification as an Activities Director is a plus.'),
('Medical Records Clerk', 'Holyoke, MA, United States', 'Administration', '2025-10-12', 'Maintain accurate and confidential patient medical records.', 'Organize and file records, ensure compliance with regulations.', 'Experience with EMR systems and HIPAA.'),
('Receptionist', 'Wayne, NJ, United States', 'Administration', '2025-09-20', 'Be the first point of contact for our facility.', 'Answer phones, greet visitors, and provide information.', 'Excellent customer service and communication skills.'),
('Speech-Language Pathologist', 'Paramus, NJ, United States', 'Rehabilitation', '2025-09-15', 'Assess and treat residents with communication and swallowing disorders.', 'Develop and implement individualized treatment plans.', 'Master''s degree and CCC-SLP certification.'),
('Business Office Manager', 'Marlton, NJ, United States', 'Administration', '2025-09-10', 'Oversee the financial operations of the facility.', 'Manage billing, payroll, and accounts payable/receivable.', 'Experience in healthcare finance or accounting.'),
('Staff Development Coordinator', 'Morristown, NJ, United States', 'Nursing', '2025-09-05', 'Plan and conduct training for all facility staff.', 'Assess training needs, develop curriculum, and maintain records.', 'RN license with experience in education or staff development.'),
('Marketing Liaison', 'Middletown, NJ, United States', 'Marketing', '2025-09-01', 'Build relationships with hospitals and community partners.', 'Generate referrals and manage the facility''s public relations.', 'Experience in healthcare marketing or sales.');
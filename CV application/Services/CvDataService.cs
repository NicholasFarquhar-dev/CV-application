using CV_application.Models;

namespace CV_application.Services;

public static class CvDataService
{
    public static CvViewModel GetCv()
    {
        return new CvViewModel
        {
            Certifications =
            [
                new Certification
                {
                    Title = "PLCnext Basic Training",
                    Provider = "Phoenix Contact",
                    Description = "PLCnext ecosystem, UI & general usage, hardware configuration, programming with PLCnext Engineer, debugging & reuse, system components, visualization"
                },
                new Certification
                {
                    Title = "Neural Networks & Deep Learning",
                    Provider = "Udemy",
                    Description = "Foundations of neural networks, forward/backpropagation, optimization, model evaluation, and practical Python implementations"
                },
                new Certification
                {
                    Title = "Software Engineering Foundations",
                    Provider = "Udemy",
                    Description = "Software development lifecycle, clean code principles, version control, testing, planning, and architectural fundamentals"
                }
            ],
            Experience =
            [
                new Experience
                {
                    Title = "Independent Contractor – Foreman",
                    Company = "Family Business",
                    Period = "Part-Time (2020 – 2025)",
                    Bullets =
                    [
                        "Coordinated daily site operations, improving workflow efficiency and maintaining zero safety incidents over five years.",
                        "Promoted to Foreman, supervising workers, managing project timelines, and ensuring compliance with safety procedures.",
                        "Assisted in blasting operations, prepared equipment, and enforced safety protocols in high-risk environments.",
                        "Developed leadership, teamwork, and problem-solving skills in fast-paced, physically demanding conditions."
                    ]
                }
            ],
            Projects =
            [
                new Project
                {
                    Name = "Foody – AI Recipe Mobile Application",
                    Period = "2025",
                    Description = "Designed and developed a mobile application leveraging AI to generate personalized recipes based on user-provided ingredients.",
                    Bullets =
                    [
                        "Implemented key features including recipe history, ingredient-based search, and social sharing functionality.",
                        "Integrated DeepSeek API for intelligent recipe generation and optimized data management with Supabase backend.",
                        "Managed the full development lifecycle: ideation, UI/UX design, coding, testing, deployment, and publication on the Google Play Store.",
                        "Achieved early adoption with initial users reporting improved recipe discovery and convenience."
                    ]
                }
            ],
            Skills =
            [
                "Programming: C#, Java, Python, SQL, HTML/CSS, XML, NOLD, Ladder, Delphi",
                "Technical: Software Engineering, Neural Networks, PLC Development, Game Development, 3D Design, Web Development",
                "Platforms: Visual Studio, Unity, Anaconda (Jupyter), MySQL, SQL Server Management Studio, Oracle SQL, NetBeans, Blender",
                "Tech Stack: C#, Java, Python, SQL, HTML/CSS, Unity, Supabase, Blender, DeepSeek API, TensorFlow",
                "Cloud & DevOps: Azure, AWS, Git/GitHub",
                "Other: SEO, UI/UX Design, Agile/Scrum, Copywriting, Digital design"
            ]
        };
    }
}

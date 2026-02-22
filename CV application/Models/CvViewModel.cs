namespace CV_application.Models;

public class CvViewModel
{
    public string Name { get; set; } = "Nicholas Farquhar";
    public string Email { get; set; } = "nicholasfarquhar17@gmail.com";
    public string Phone { get; set; } = "076 320 8219";
    public string GitHub { get; set; } = "NicholasFarquhar-dev";

    public string Summary { get; set; } = 
        "Aspiring Developer passionate about solving complex problems and building innovative solutions. Hands-on experience in mobile application development, AI integration, and full-stack projects. Proven ability to lead projects and teams, delivering results from ideation to deployment with a focus on efficiency, user experience, and clean, maintainable code. Strong skills in C#, Java, Python, SQL, Unity, cloud platforms, and database management.";

    public Education Education { get; set; } = new();
    public List<Certification> Certifications { get; set; } = [];
    public List<Experience> Experience { get; set; } = [];
    public List<Project> Projects { get; set; } = [];
    public List<string> Skills { get; set; } = [];
}

public class Education
{
    public string Institution { get; set; } = "IIE MSA (Monash) Gauteng, Ruimsig";
    public string Degree { get; set; } = "Bachelor of Computer Science in Application Development";
    public string Graduation { get; set; } = "Expected Graduation, 2026";
    public string Average { get; set; } = "Cumulative Average of years 1 and 2: 80.6%";
    public List<string> Coursework { get; set; } = [
        "Object-Oriented Software Development (C#, Java)",
        "Data Structures & Algorithmic Problem Solving",
        "Relational Database Design & SQL",
        "Cloud-Based Application Development",
        "Cybersecurity & Secure Systems Design",
        "Network Engineering & Infrastructure Fundamentals",
        "Systems Analysis",
        "Project Management",
        "IT Professional Practice"
    ];
}

public class Certification
{
    public string Title { get; set; } = "";
    public string Provider { get; set; } = "";
    public string Description { get; set; } = "";
}

public class Experience
{
    public string Title { get; set; } = "";
    public string Company { get; set; } = "";
    public string Period { get; set; } = "";
    public List<string> Bullets { get; set; } = [];
}

public class Project
{
    public string Name { get; set; } = "";
    public string Period { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Bullets { get; set; } = [];
}

namespace Hospital.Web.Models;

public static class SiteContent
{
    public static readonly DepartmentModel[] Departments =
    [
        CreateDepartment(
            "cardiology",
            "Cardiology",
            "Advanced cardiac diagnostics, interventional procedures, and rehabilitation.",
            "fa-heart-pulse",
            "https://images.unsplash.com/photo-1576091160399-112ba8d25d1d?w=1600&q=80",
            [
                "Cardiology is a branch of medicine that deals with disorders of the heart and the circulatory system. This includes diagnosis and treatment of congenital heart defects, coronary artery disease, valvular heart disease, electrophysiology, and heart failure.",
                "Physicians specializing in this field are known as cardiologists. Related fields include cardiac surgery and paediatric cardiology, each following distinct training pathways so that adult and paediatric heart conditions are managed by the appropriate specialist."
            ],
            [
                "Adult cardiology",
                "Interventional cardiology",
                "Electrophysiology",
                "Heart failure management",
                "Preventive cardiac care"
            ],
			"At CarePoint Hospital we bring together experienced cardiologists, modern cath-lab facilities, and 24/7 emergency cardiac support. Appointments can be booked online or at our front desk."),
        CreateDepartment(
            "neurosurgery",
            "Neurosurgery",
            "Brain, spine, and neurotrauma care with advanced surgical protocols.",
            "fa-brain",
            "https://images.unsplash.com/photo-1559757175-0eb30cd8c063?w=1600&q=80",
            [
                "Neurosurgery focuses on surgical treatment of disorders affecting the brain, spine, and peripheral nerves. Our team manages trauma, tumours, degenerative spine disease, and complex cranial conditions with multidisciplinary support."
            ],
            ["Spine surgery", "Neurotrauma", "Brain tumour surgery", "Minimally invasive neurosurgery"],
            "Our neurosurgical unit works closely with ICU, radiology, and rehabilitation teams for complete recovery pathways."),
        CreateDepartment(
            "urology",
            "Urology",
            "Kidney, bladder, and men's health — including endourology and stone management.",
            "fa-droplet",
            "https://images.unsplash.com/photo-1584464491033-0660f7040686?w=1600&q=80",
            [
                "Urology addresses diseases of the urinary tract in men and women, and the male reproductive system. Services include endoscopic procedures, stone treatment, prostate care, and reconstructive urology."
            ],
            ["Endourology", "Renal stones", "Prostate care", "Uro-oncology support"],
            "Same-day consults are available for acute urinary symptoms; book online or walk in to our urology desk."),
        CreateDepartment(
            "gastroenterology",
            "Gastroenterology",
            "Digestive health, endoscopy, and liver care under one coordinated team.",
            "fa-stethoscope",
            "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=1600&q=80",
            [
                "Gastroenterology covers the digestive system — oesophagus, stomach, intestines, liver, gallbladder, and pancreas. We offer diagnostic endoscopy, medical management of IBD, liver disease, and nutritional support."
            ],
            ["Upper & lower GI endoscopy", "Hepatology", "IBD clinic", "Therapeutic endoscopy"],
            "Our gastroenterologists coordinate with surgery and radiology for timely diagnosis and treatment."),
        CreateDepartment(
            "nephrology",
            "Nephrology",
            "Kidney care, dialysis, and chronic kidney disease management.",
            "fa-vial-circle-check",
            "https://images.pexels.com/photos/8460354/pexels-photo-8460354.jpeg?auto=compress&cs=tinysrgb&w=1600",
            [
                "Nephrology is dedicated to kidney health — from early CKD screening to dialysis and transplant preparation. We focus on slowing disease progression and improving quality of life."
            ],
            ["Dialysis services", "CKD management", "Hypertension & kidney link", "Electrolyte disorders"],
            "Multidisciplinary rounds include dietetics and cardiology when needed for complex renal patients."),
        CreateDepartment(
            "general-surgery",
            "General Surgery",
            "Laparoscopic and open surgical care across abdominal and soft-tissue conditions.",
            "fa-user-doctor",
            "https://images.unsplash.com/photo-1582750433449-648ed127bb54?w=1600&q=80",
            [
                "General surgery provides evaluation and operative treatment for a wide range of conditions including hernia, gallbladder disease, appendicitis, and proctology. Minimally invasive techniques are used wherever appropriate."
            ],
            ["Laparoscopic surgery", "Hernia repair", "Gallbladder surgery", "Proctology"],
            "Pre-operative assessment and post-operative nursing pathways ensure safe, structured recovery."),
        CreateDepartment(
            "obstetrics-and-gynaecology",
            "Obstetrics and Gynaecology",
            "Women's wellness, maternity, and minimally invasive gynaecological surgery.",
            "fa-person-pregnant",
            "https://images.pexels.com/photos/7089401/pexels-photo-7089401.jpeg?auto=compress&cs=tinysrgb&w=1600",
            [
                "Our OB-GYN department supports women through every life stage — routine wellness, high-risk pregnancy, labour & delivery, and gynaecological surgery with a family-centred approach."
            ],
            ["Maternity & delivery", "High-risk pregnancy", "Minimally invasive gynaecology", "Fertility support"],
            "Dedicated labour suites and NICU liaison ensure mother and baby receive continuous, compassionate care."),
        CreateDepartment(
            "general-medicine",
            "General Medicine",
            "Primary and complex medical care for adults — diabetes, infections, and more.",
            "fa-notes-medical",
            "https://images.unsplash.com/photo-1560250097-0b93528c311a?w=1600&q=80",
            [
                "General medicine (internal medicine) manages a broad spectrum of adult illnesses including diabetes, hypertension, infectious diseases, and multi-system disorders requiring coordinated specialist input."
            ],
            ["Diabetes & metabolic care", "Infectious diseases", "Geriatric medicine", "Preventive health"],
            "Our physicians serve as the central hub for referrals to cardiology, nephrology, and other specialties."),
        CreateDepartment(
            "orthopedics",
            "Orthopedics",
            "Joint replacement, sports medicine, spine care, and trauma recovery.",
            "fa-bone",
            "https://images.unsplash.com/photo-1582719471384-894fbb16e074?w=1600&q=80",
            [
                "Orthopedics treats conditions of bones, joints, ligaments, tendons, and muscles. Services include fracture care, arthroscopy, joint replacement, and sports injury rehabilitation."
            ],
            ["Joint replacement", "Sports injuries", "Spine & back care", "Trauma orthopedics"],
            "Physiotherapy and pain management work alongside surgical teams for faster return to mobility."),
        CreateDepartment(
            "radiology",
            "Radiology",
            "MRI, CT, ultrasound, X-ray, and interventional imaging with rapid reporting.",
            "fa-x-ray",
            "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=1600&q=80",
            [
                "Radiology uses medical imaging to diagnose and guide treatment. Techniques include X-ray, ultrasound, CT, MRI, and fluoroscopy. Interventional radiology enables minimally invasive, image-guided procedures.",
                "Our radiologists, radiographers, and nursing staff work as one team to deliver accurate reports and support emergency and elective care across the hospital."
            ],
            ["CT & MRI", "Ultrasound", "Interventional radiology", "Onco-imaging"],
            "Reports are prioritised for emergency cases; outpatient imaging slots are available six days a week."),
        CreateDepartment(
            "pediatrics",
            "Pediatrics",
            "Family-centered care from newborn screening to adolescent health.",
            "fa-child",
            "https://images.unsplash.com/photo-1631815588090-d4bfec5b1ccb?w=1600&q=80",
            [
                "Paediatrics is devoted to the health and medical care of infants, children, and adolescents. We provide vaccination, growth monitoring, NICU liaison, and treatment of childhood illnesses."
            ],
            ["NICU liaison", "Developmental paediatrics", "Childhood infections", "Adolescent health"],
            "Child-friendly wards and counselling for parents are central to our paediatric philosophy."),
        CreateDepartment(
            "anaesthesiology",
            "Anaesthesiology",
            "Operating theatre anaesthesia, sedation, and pain management services.",
            "fa-syringe",
            "https://images.unsplash.com/photo-1537368916905-0873e8dbeff2?w=1600&q=80",
            [
                "Anaesthesiology ensures safe anaesthesia for surgery, critical care support, and acute and chronic pain management. Our specialists assess every patient pre-operatively to tailor the safest plan."
            ],
            ["OT anaesthesia", "Regional anaesthesia", "Critical care support", "Pain clinic"],
            "The department supports all surgical specialties and emergency operations around the clock."),
        CreateDepartment(
            "oncology",
            "Oncology",
            "Cancer diagnosis support, chemotherapy coordination, and palliative care links.",
            "fa-ribbon",
            "https://images.unsplash.com/photo-1576091160550-2173dba999ef?w=1600&q=80",
            [
                "Oncology coordinates cancer care pathways — diagnosis staging with radiology, medical oncology planning, surgical oncology referrals, and supportive care for patients and families."
            ],
            ["Chemotherapy day care", "Tumour board reviews", "Palliative support", "Survivorship follow-up"],
            "We partner with national oncology networks for second opinions and advanced protocols when required."),
        CreateDepartment(
            "rheumatology",
            "Rheumatology",
            "Joint, muscle, and autoimmune disorders — arthritis, lupus, and more.",
            "fa-hand",
            "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=1600&q=80",
            [
                "Rheumatology diagnoses and treats conditions affecting joints, muscles, and connective tissue, including rheumatoid arthritis, osteoarthritis, gout, and autoimmune diseases. Early diagnosis improves long-term outcomes."
            ],
            ["Rheumatoid arthritis", "Osteoarthritis", "Autoimmune disorders", "Gout & spondyloarthropathy"],
            "Our rheumatologists use targeted therapy and physiotherapy referrals for comprehensive care."),
        CreateDepartment(
            "vascular-and-endovascular",
            "Vascular and Endovascular",
            "Peripheral arterial disease, varicose veins, and minimally invasive vascular surgery.",
            "fa-heart-circle-bolt",
            "https://images.unsplash.com/photo-1586773860418-d372322d6fce?w=1600&q=80",
            [
                "Vascular and endovascular surgery treats diseases of arteries and veins — from varicose veins and DVT to peripheral arterial disease and aneurysms, often using catheter-based minimally invasive techniques."
            ],
            ["Peripheral arterial disease", "Varicose vein treatment", "Endovascular repair", "Dialysis access"],
            "Hybrid operating facilities support both open and endovascular approaches under one team.")
    ];

    public static readonly DoctorModel[] Doctors =
    [
        new("Dr. Suhas Gowda H.S", "Chief of Cardiology", "Cardiology", "22+ years",
            "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?w=800&q=85&fit=crop&crop=faces",
            ["Interventional cardiology", "Heart failure clinic"], "cardiology", "MBBS, MD (Medicine), DM (Cardiology)"),
        new("Dr. Chiranth", "Senior Consultant — Neurosurgery", "Neurosurgery", "17+ years",
            "https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?w=800&q=85&fit=crop&crop=faces",
            ["Spine surgery", "Neurotrauma"], "neurosurgery", "MBBS, MS (General Surgery), MCh (Neurosurgery)"),
        new("Dr. Siddarth", "Consultant Urologist", "Urology", "16+ years",
            "https://images.unsplash.com/photo-1584464491033-0660f7040686?w=800&q=85&fit=crop&crop=faces",
            ["Endourology", "Renal stones"], "urology", "MBBS, MS (General Surgery), MCh (Urology)"),
        new("Dr. Manasa P L", "Consultant Nephrologist", "Nephrology", "14+ years",
            "https://images.pexels.com/photos/8460354/pexels-photo-8460354.jpeg?auto=compress&cs=tinysrgb&w=800&h=800&fit=crop",
            ["Dialysis", "CKD management"], "nephrology", "MBBS, MD (General Medicine), DM (Nephrology)"),
        new("Dr. Jeevan SB", "Consultant General Surgeon", "General Surgery", "19+ years",
            "https://images.unsplash.com/photo-1582750433449-648ed127bb54?w=800&q=85&fit=crop&crop=faces",
            ["Laparoscopic surgery", "Proctology"], "general-surgery", "MBBS, MS (General Surgery)"),
        new("Dr. Suvarna Rao", "OB-GYN Lead", "Obstetrics and Gynaecology", "16+ years",
            "https://images.pexels.com/photos/5327585/pexels-photo-5327585.jpeg?auto=compress&cs=tinysrgb&w=800&h=800&fit=crop",
            ["Minimally invasive surgery", "High-risk pregnancy"], "obstetrics-and-gynaecology", "MBBS, MS (Obstetrics & Gynaecology)"),
        new("Dr. Pruthvi Shetty", "Consultant Physician", "General Medicine", "21+ years",
            "https://images.unsplash.com/photo-1560250097-0b93528c311a?w=800&q=85&fit=crop&crop=faces",
            ["Diabetes & metabolic care", "Infectious diseases"], "general-medicine", "MBBS, MD (General Medicine)"),
        new("Dr. Ram Kumar", "Orthopedic Surgeon", "Orthopedics", "15+ years",
            "https://images.unsplash.com/photo-1594824476967-48c8b964273f?w=800&q=85&fit=crop&crop=faces",
            ["Joint replacement", "Sports injuries"], "orthopedics", "MBBS, MS (Orthopedics)"),
        new("Dr. Rohit Sank", "Consultant Radiologist", "Radiology", "20+ years",
            "https://images.unsplash.com/photo-1651008376811-b90baee60c1f?w=800&q=85&fit=crop&crop=faces",
            ["Onco-imaging", "AI-assisted reads"], "radiology", "MBBS, MD (Radiodiagnosis)"),
        new("Dr. Venu Gopal", "Pediatric Specialist", "Pediatrics", "14+ years",
            "https://images.unsplash.com/photo-1622253692010-333f2da6031d?w=800&q=85&fit=crop&crop=faces",
            ["NICU liaison", "Developmental paediatrics"], "pediatrics", "MBBS, MD (Paediatrics)"),
        new("Dr. Durgesh", "Chief Anaesthetist", "Anaesthesiology", "23+ years",
            "https://images.unsplash.com/photo-1537368916905-0873e8dbeff2?w=800&q=85&fit=crop&crop=faces",
            ["OT anaesthesia", "Pain management"], "anaesthesiology", "MBBS, MD (Anaesthesiology)")
    ];

    public static readonly TestimonialModel[] Testimonials =
    [
        new("The team made a stressful diagnosis feel manageable. Every step was explained with empathy and clarity.", "R. Kapoor", "Patient — Cardiac care", 5),
        new("World-class facilities and spotless wards. Our daughter's surgery and recovery exceeded expectations.", "L. Fernandes", "Parent — Pediatrics", 5),
        new("From emergency triage to discharge, the coordination between departments was seamless.", "M. Alves", "Patient — Emergency", 5),
        new("Professional, calm, and precise. CarePoint Hospital sets the standard for tertiary care in the region.", "S. Iyer", "Corporate health partner", 5)
    ];

    public static readonly ServiceModel[] Services =
    [
        new("Diagnostics Hub", "Same-day imaging, lab panels, and specialist consult routing.", "fa-microscope"),
        new("Surgical Suites", "Modular theatres with HEPA filtration and robotics-ready infrastructure.", "fa-user-doctor"),
        new("Rehabilitation", "Physio, occupational therapy, and cardiac rehab under one roof.", "fa-person-walking"),
        new("Pharmacy 24/7", "Clinical pharmacy support with medication reconciliation at admission.", "fa-pills")
    ];

    public static readonly BlogPreviewModel[] BlogPosts =
    [
        new("Heart Health in Monsoon Season", "Humidity and blood pressure: what to monitor and when to seek care.", "May 2, 2026", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", "Wellness"),
        new("Understanding Stroke FAST", "A quick refresher on recognition and our golden-hour pathway.", "April 18, 2026", "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=800&q=80", "Neurology"),
        new("Maternity Tour: What to Expect", "A walkthrough of suites, lactation support, and visitor policies.", "April 5, 2026", "https://images.pexels.com/photos/7088526/pexels-photo-7088526.jpeg?auto=compress&cs=tinysrgb&w=800", "Women's health")
    ];

    public static readonly FaqItem[] Faqs =
    [
        new("How do I book an appointment?", "Use the online appointment form, call our helpline, or visit the front desk. Same-week slots are available for most specialties."),
        new("Do you accept insurance?", "We partner with major insurers and TPAs. Bring your policy card and a valid ID for cashless processing where applicable."),
        new("Is emergency care available 24/7?", "Yes. Our emergency department and imaging are staffed around the clock with rapid response teams."),
        new("Can I access my reports online?", "Discharge summaries and select lab results are available through our patient portal after verification."),
        new("What should I bring for admission?", "Government ID, insurance documents, current medication list, and any referral letters from your physician.")
    ];

    public static readonly StatModel[] Stats =
    [
        new("850", "Beds", "+"),
        new("120", "Specialists", "+"),
        new("45", "Years of trust", ""),
        new("98", "Patient satisfaction", "%")
    ];

    public static DepartmentModel? GetDepartmentBySlug(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        return Departments.FirstOrDefault(d =>
            string.Equals(d.Slug, slug, StringComparison.OrdinalIgnoreCase));
    }

    public static IEnumerable<DoctorModel> GetDoctorsForDepartment(string? departmentNameOrSlug)
    {
        if (string.IsNullOrWhiteSpace(departmentNameOrSlug))
        {
            return [];
        }

        var department = Departments.FirstOrDefault(d =>
            string.Equals(d.Name, departmentNameOrSlug, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(d.Slug, departmentNameOrSlug, StringComparison.OrdinalIgnoreCase));

        if (department is not null)
        {
            return Doctors.Where(d =>
                string.Equals(d.DepartmentSlug, department.Slug, StringComparison.OrdinalIgnoreCase));
        }

        return Doctors.Where(d =>
            string.Equals(d.Specialty, departmentNameOrSlug, StringComparison.OrdinalIgnoreCase));
    }

    public static IEnumerable<DoctorModel> GetDoctorsForDepartment(DepartmentModel department) =>
        GetDoctorsForDepartment(department.Slug);

    public static readonly string[] GalleryImages =
    [
        "https://images.unsplash.com/photo-1519494026892-80bbd2d6fd0d?w=900&q=80",
        "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=900&q=80",
        "https://images.unsplash.com/photo-1586773860418-d372322d6fce?w=900&q=80",
        "https://images.unsplash.com/photo-1516549655169-09f33549a4a8?w=900&q=80",
        "https://images.pexels.com/photos/7088484/pexels-photo-7088484.jpeg?auto=compress&cs=tinysrgb&w=900",
        "https://images.unsplash.com/photo-1538108149393-fbbd81895907?w=900&q=80",
        "https://images.unsplash.com/photo-1582719471384-894fbb16e074?w=900&q=80",
        "https://images.pexels.com/photos/3845126/pexels-photo-3845126.jpeg?auto=compress&cs=tinysrgb&w=900",
        "https://images.unsplash.com/photo-1576091160550-2173dba999ef?w=900&q=80"
    ];

    private static DepartmentModel CreateDepartment(
        string slug,
        string name,
        string summary,
        string iconClass,
        string imageUrl,
        string[] overviewParagraphs,
        string[]? specializationPoints = null,
        string? hospitalNote = null) =>
        new(slug, name, summary, iconClass, imageUrl, overviewParagraphs, specializationPoints, hospitalNote);
}

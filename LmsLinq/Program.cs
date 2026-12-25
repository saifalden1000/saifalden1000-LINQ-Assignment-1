using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;


var db = LmsDb.CreateSeeded(seed: 42);


var today = new DateTime(2026, 3, 15);

// Q01 Method Syntax
var q01Method = db.StudentList
    .Where(student =>
        student.AdmissionDate.Year == 2025 &&
        (student.User.LastLoginAtUtc == null ||
         student.User.LastLoginAtUtc <= today.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .ThenBy(student => student.StudentNumber)
    .Select(student => new
    {
        student.StudentNumber,
        FullName = $"{student.User.FirstName} {student.User.LastName}",
        LastLogin = student.User.LastLoginAtUtc.HasValue
            ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd")
            : "never"
    });

//foreach (var student in q01Method)
//{
//    Console.WriteLine($"{student.StudentNumber} {student.FullName} last login: {student.LastLogin}");
//}

// Q01 Query Syntax
var q01Query =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025 &&
          (student.User.LastLoginAtUtc == null ||
           student.User.LastLoginAtUtc <= today.AddDays(-30))
    orderby student.User.LastLoginAtUtc, student.StudentNumber
    select new
    {
        student.StudentNumber,
        FullName = $"{student.User.FirstName} {student.User.LastName}",
        LastLogin = student.User.LastLoginAtUtc.HasValue
            ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd")
            : "never"
    };

//foreach (var student in q01Query)
//{
//    Console.WriteLine($"{student.StudentNumber} {student.FullName} last login: {student.LastLogin}");
//}


// Q02

var q02Course = db.CourseList
    .First(course => course.Code == "CS101");

var q02Module = q02Course.Modules
    .OrderBy(module => module.SortOrder)
    .First();

var q02Method = q02Module.Lessons
    .OrderBy(lesson => lesson.SortOrder)
    .Select(lesson => new
    {
        lesson.Title,
        Minutes = lesson.EstimatedMinutes ?? 0
    });

var lessonNumber = 1;

//foreach (var lesson in q02Method)
//{
//    Console.WriteLine($"{lessonNumber}. {lesson.Title} ({lesson.Minutes} min)");
//    lessonNumber++;
//}

//Console.WriteLine($"Total module time: {q02Module.Lessons.Sum(lesson => lesson.EstimatedMinutes ?? 0)} min");

var q02Query =
    from course in db.CourseList
    where course.Code == "CS101"
    let module = course.Modules.OrderBy(module => module.SortOrder).First()
    from lesson in module.Lessons
    orderby lesson.SortOrder
    select new
    {
        lesson.Title,
        Minutes = lesson.EstimatedMinutes ?? 0,
        TotalMinutes = module.Lessons.Sum(lesson => lesson.EstimatedMinutes ?? 0)
    };

lessonNumber = 1;

//foreach (var lesson in q02Query)
//{
//    Console.WriteLine($"{lessonNumber}. {lesson.Title} ({lesson.Minutes} min)");
//    lessonNumber++;
//}

//Console.WriteLine($"Total module time: {q02Query.First().TotalMinutes} min");





//Q03


var q03 = db.SectionList
    .Where(section =>
        section.Term.TermCode == "2026-SPRING" &&
        section.Enrollments.Count == 0)
    .OrderBy(section => section.SectionCode)
    .Select(section => new
    {
        section.SectionCode,
        Course = section.Course.Title,
        section.Capacity
    });

//foreach (var section in q03)
//{
//    Console.WriteLine($"{section.SectionCode} {section.Course} (capacity {section.Capacity})");
//}



//Q04



var q04 = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5)
    .Select(instructor => new
    {
        HireDate = instructor.HireDate.ToString("yyyy-MM-dd"),
        Name = $"{instructor.User.FirstName} {instructor.User.LastName}",
        Title = instructor.AcademicTitle
    });

//foreach (var instructor in q04)
//{
//    Console.WriteLine($"{instructor.HireDate} {instructor.Name}, {instructor.Title}");
//}





//Q05


var q05 = db.StudentList
    .Where(student => student.StudentNumber == "S202500108")
    .SelectMany(student => student.Enrollments)
    .Where(enrollment =>
        enrollment.EnrollmentStatus.Code == "ENROLLED" &&
        enrollment.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots.Select(slot => new
    {
        slot.DayCode,
        DayOrder = slot.DayCode switch
        {
            'S' => 0,
            'M' => 1,
            'T' => 2,
            'W' => 3,
            'R' => 4,
            'F' => 5,
            _ => 6
        },
        slot.StartTime,
        slot.EndTime,
        CourseCode = enrollment.Section.Course.Code,
        CourseTitle = enrollment.Section.Course.Title,
        Room = enrollment.Section.Location
    }))
    .OrderBy(classSession => classSession.DayOrder)
    .ThenBy(classSession => classSession.StartTime);

//foreach (var classSession in q05)
//{
//    Console.WriteLine(
//        $"{classSession.DayCode} {classSession.StartTime:HH:mm}-{classSession.EndTime:HH:mm} {classSession.CourseCode} {classSession.CourseTitle} @ {classSession.Room}");
//}




//Q06




var q06 = db.InstructorList
    .Where(instructor => instructor.EmployeeNumber == "EMP-2015-1000")
    .SelectMany(instructor => instructor.SectionAssignments)
    .Select(assignment => assignment.Section)
    .Where(section =>
        section.Term.TermCode == "2026-SPRING" &&
        section.Term.StartDate <= DateOnly.FromDateTime(today) &&
        section.Term.EndDate >= DateOnly.FromDateTime(today))
    .Select(section => new
    {
        Section = section.SectionCode,
        Capacity = section.Capacity,
        Enrolled = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.CountsTowardCapacity),
        Waitlist = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "WAITLIST")
    })
    .Select(section => new
    {
        section.Section,
        section.Enrolled,
        section.Capacity,
        FillPercent = section.Capacity == 0
            ? 0
            : (int)Math.Round(100.0 * section.Enrolled / section.Capacity),
        section.Waitlist
    })
    .OrderByDescending(section => section.FillPercent);

//foreach (var section in q06)
//{
//    Console.WriteLine(
//        $"{section.Section} {section.Enrolled}/{section.Capacity} ({section.FillPercent}%) waitlist {section.Waitlist}");
//}



//Q07


var q07 = db.PaymentMethodList
    .Select(paymentMethod => new
    {
        paymentMethod.Name,
        TotalCollected = paymentMethod.Payments.Sum(payment => payment.Amount),
        LargestPayment = paymentMethod.Payments.Count == 0
            ? 0m
            : paymentMethod.Payments.Max(payment => payment.Amount)
    })
    .OrderByDescending(paymentMethod => paymentMethod.TotalCollected);

//foreach (var paymentMethod in q07)
//{
//    Console.WriteLine(
//        $"{paymentMethod.Name,-45} {paymentMethod.TotalCollected:N0} EGP   largest {paymentMethod.LargestPayment:N0}");
//}



//Q08



var q08 = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments.Any(assignment =>
        assignment.Section.Term.TermCode == "2026-SPRING"))
    .Select(instructor => new
    {
        Department = instructor.Department.Code,
        Name = $"{instructor.User.FirstName} {instructor.User.LastName}",
        Title = instructor.AcademicTitle
    });

//foreach (var instructor in q08)
//{
//    Console.WriteLine($"{instructor.Department} {instructor.Name} ({instructor.Title})");
//}



//Q09




var searchTerm = "data";

var globalResultCount =
    db.CourseList.Count(course =>
        course.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        course.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
    + db.ProgramList.Count(program =>
        program.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        program.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
    + db.DepartmentList.Count(department =>
        department.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        department.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

var q09 = db.CourseList
    .Where(course =>
        course.Code.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
        course.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
    .OrderBy(course => course.Code)
    .Select(course => $"{course.Code} {course.Title}");

//Console.WriteLine($"{globalResultCount} results; Courses tab:");

//foreach (var course in q09)
//{
//    Console.WriteLine(course);
//}


//Q10


var q10 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .Where(section =>
        section.Enrollments.Count(e =>
            e.EnrollmentStatus.CountsTowardCapacity) < section.Capacity)
    .Select(section => new
    {
        section.SectionCode,
        NextStudent = section.Enrollments
            .Where(e =>
                e.EnrollmentStatus.Code == "WAITLIST" &&
                e.WaitlistPosition != null)
            .OrderBy(e => e.WaitlistPosition)
            .Select(e => new
            {
                StudentNumber = e.Student.StudentNumber,
                Position = e.WaitlistPosition
            })
            .FirstOrDefault()
    })
    .Where(section => section.NextStudent != null);

//foreach (var section in q10)
//{
//    Console.WriteLine(
//        $"{section.SectionCode}: promote {section.NextStudent!.StudentNumber} (waitlist #{section.NextStudent.Position})");
//}



//Q11


var q11 = db.SectionList
    .Where(section => section.SectionCode == "CS101-T6-S1")
    .SelectMany(section => section.Enrollments)
    .Where(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED")
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip(10)
    .Take(10)
    .Select(enrollment =>
        $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}");

//Console.WriteLine(string.Join(" | ", q11));



//Q12



var q12Invoice = db.InvoiceList
    .FirstOrDefault(invoice =>
        invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

if (q12Invoice != null)
{
    foreach (var item in q12Invoice.Items)
    {
        var amount = item.LineAmount ?? item.Quantity * item.UnitPrice;
        //Console.WriteLine($"{item.Description,-40} {amount:N0}");
    }

    var remaining = q12Invoice.TotalAmount - q12Invoice.PaidAmount;

    //Console.WriteLine(
    //    $"Total {q12Invoice.TotalAmount:N0}   Paid {q12Invoice.PaidAmount:0.0}   Remaining {remaining:0.0}");
}




//Q13



var q13 = db.InvoiceList
    .Where(invoice => invoice.PaidAmount < invoice.TotalAmount)
    .Select(invoice => invoice.Student.User.Email)
    .Distinct()
    .OrderBy(email => email)
    .Select((email, index) => new
    {
        Email = email,
        BatchNumber = index / 100 + 1
    })
    .GroupBy(recipient => recipient.BatchNumber)
    .Select(batch => new
    {
        Count = batch.Count(),
        FirstEmail = batch.First().Email,
        LastEmail = batch.Last().Email
    });

//foreach (var batch in q13)
//{
//    Console.WriteLine(
//        $"batch of {batch.Count}: {batch.FirstEmail} .. {batch.LastEmail}");
//}


//Q14

var q14Student = db.StudentList
    .First(student => student.StudentNumber == "S202400059");

var q14Membership = q14Student.Memberships
    .First(membership => membership.IsActive);

var q14Program = q14Membership.Program;

var q14PassedCourseIds = q14Student.Enrollments
    .Where(enrollment =>
        enrollment.FinalScore.HasValue &&
        enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)
    .Select(enrollment => enrollment.Section.CourseId)
    .Distinct()
    .ToList();

var q14EligibleCourses = q14Program.ProgramCourses
    .Select(programCourse => programCourse.Course)
    .Where(course =>
        course.IsActive &&
        !q14PassedCourseIds.Contains(course.Id))
    .Where(course => course.Prerequisites.All(prerequisite =>
        q14Student.Enrollments.Any(enrollment =>
            enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId &&
            enrollment.FinalScore.HasValue &&
            enrollment.FinalScore.Value >= prerequisite.MinimumGradePercent)))
    .OrderBy(course => course.Code)
    .Select(course => course.Code);

//Console.WriteLine($"{q14Program.Code}, passed {q14PassedCourseIds.Count} courses");
//Console.WriteLine(string.Join(", ", q14EligibleCourses));


//Q15


var q15 = db.StudentList
    .Where(student =>
        student.CurrentGpa.HasValue &&
        student.CurrentGpa.Value < 2.0m)
    .SelectMany(student => student.Enrollments
        .Where(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED" &&
            enrollment.Section.Term.TermCode == "2026-SPRING" &&
            enrollment.AttendanceRecords.Any(record =>
                record.AttendanceStatus.Code == "ABSENT"))
        .Select(enrollment => new
        {
            student.StudentNumber,
            GPA = student.CurrentGpa.Value,
            Course = enrollment.Section.Course.Code
        }))
    .Distinct();

//foreach (var student in q15)
//{
//    Console.WriteLine($"{student.StudentNumber} {student.GPA:F2} {student.Course}");
//}



//Q16


var q16 = db.EnrollmentList
    .Where(enrollment =>
        enrollment.Section.Term.TermCode == "2025-SPRING" &&
        enrollment.Section.AttendanceSessions.Count > 0 &&
        enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count &&
        enrollment.AttendanceRecords.All(record =>
            record.AttendanceStatus.CountsAsPresent &&
            record.AttendanceStatus.Code != "LATE"))
    .Select(enrollment => new
    {
        Student = enrollment.Student.StudentNumber,
        Course = enrollment.Section.Course.Code,
        Sessions = enrollment.Section.AttendanceSessions.Count
    });

//foreach (var enrollment in q16)
//{
//    Console.WriteLine($"{enrollment.Student} {enrollment.Course} ({enrollment.Sessions} sessions)");
//}



//Q17



var q17 = db.StudentList
    .Where(student =>
        student.CurrentGpa.HasValue &&
        student.CurrentGpa.Value < 2.0m &&
        student.Enrollments.Any(enrollment =>
            enrollment.Section.Term.TermCode == "2026-SPRING" &&
            enrollment.EnrollmentStatus.Code == "ENROLLED") &&
        student.Invoices.Sum(invoice =>
            invoice.TotalAmount - invoice.PaidAmount) > 0)
    .Select(student => new
    {
        student.StudentNumber,
        GPA = student.CurrentGpa!.Value,
        Owes = student.Invoices.Sum(invoice =>
            invoice.TotalAmount - invoice.PaidAmount)
    })
    .OrderBy(student => student.GPA)
    .ThenByDescending(student => student.Owes);

//foreach (var student in q17)
//{
//    Console.WriteLine($"{student.StudentNumber} GPA {student.GPA:F2} owes {student.Owes}");
//}



//Q18



var q18 = db.EnrollmentList
    .Where(enrollment =>
        enrollment.Section.Term.TermCode == "2025-SPRING" &&
        enrollment.FinalScore.HasValue)
    .GroupBy(enrollment => new
    {
        enrollment.Section.Course.Id,
        enrollment.Section.Course.Code
    })
    .Select(courseGroup => new
    {
        courseGroup.Key.Code,
        Average = courseGroup.Average(enrollment => enrollment.FinalScore!.Value),
        Minimum = courseGroup.Min(enrollment => enrollment.FinalScore!.Value),
        Maximum = courseGroup.Max(enrollment => enrollment.FinalScore!.Value)
    })
    .OrderBy(course => course.Average)
    .Take(5);

//foreach (var course in q18)
//{
//    Console.WriteLine(
//        $"{course.Code} avg {course.Average:F2} min {course.Minimum:F2} max {course.Maximum:F2}");
//}



//Q19


var q19Student = db.StudentList
    .First(student => student.StudentNumber == "S202300178");

var q19Transcript = q19Student.Enrollments
    .Where(enrollment => enrollment.FinalScore.HasValue)
    .OrderBy(enrollment => enrollment.Section.Term.StartDate)
    .ThenBy(enrollment => enrollment.Section.Course.Code)
    .Select(enrollment => new
    {
        Term = enrollment.Section.Term.TermCode,
        Course = enrollment.Section.Course.Code,
        Grade = enrollment.FinalGrade,
        CreditHours = enrollment.Section.Course.CreditHours,
        CreditsEarned = enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore
            ? enrollment.Section.Course.CreditHours
            : 0m
    })
    .ToList();

foreach (var course in q19Transcript)
{
    Console.WriteLine($"{course.Term}    {course.Course}    {course.Grade}    {course.CreditHours:0}h");
}

var q19CreditsEarned = q19Transcript.Sum(course => course.CreditsEarned);

var q19LastTerm = q19Student.Enrollments
    .OrderByDescending(enrollment => enrollment.Section.Term.StartDate)
    .Select(enrollment => enrollment.Section.Term.TermCode)
    .FirstOrDefault();

//Console.WriteLine($"Credits earned: {q19CreditsEarned:0}h");
//Console.WriteLine($"Last term studied: {q19LastTerm ?? "None"}");



//Q20


var q20 = db.CourseList
    .Select(course => new
    {
        course.Code,
        Sections = course.Sections
            .Where(section => section.Term.TermCode == "2026-SPRING")
    })
    .Where(course =>
        course.Sections.Any() &&
        course.Sections.All(section =>
            section.Capacity > 0 &&
            section.Enrollments.Count(enrollment =>
                enrollment.EnrollmentStatus.CountsTowardCapacity) * 100
                >= section.Capacity * 80) &&
        course.Sections.Any(section =>
            section.Enrollments.Any(enrollment =>
                enrollment.EnrollmentStatus.Code == "WAITLIST")))
    .Select(course => new
    {
        course.Code,
        SectionCount = course.Sections.Count()
    });

foreach (var course in q20)
{
    Console.WriteLine($"{course.Code}: {course.SectionCount} sections");
}

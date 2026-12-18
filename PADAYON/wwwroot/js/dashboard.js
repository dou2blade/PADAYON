(function () {
    const now = new Date();
    const year = now.getFullYear();
    const month = now.getMonth();
    const today = now.getDate();

    const monthNames = [
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];
    const weekdays = ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"];

    const headerEl = document.getElementById("cal-month-year");
    const grid = document.getElementById("cal-days");

    if (headerEl && grid) {
        headerEl.textContent = `${monthNames[month]} ${year}`;
        grid.innerHTML = "";

        weekdays.forEach(day => {
            const el = document.createElement("div");
            el.className = "cal-weekday";
            el.textContent = day;
            grid.appendChild(el);
        });

        const firstDayIndex = new Date(year, month, 1).getDay();
        const daysInMonth = new Date(year, month + 1, 0).getDate();

        for (let i = 0; i < firstDayIndex; i++) {
            grid.appendChild(document.createElement("div"));
        }

        for (let day = 1; day <= daysInMonth; day++) {
            const el = document.createElement("div");
            el.className = "cal-day" + (day === today ? " cal-today" : "");
            el.textContent = day;
            grid.appendChild(el);
        }
    }
})();

function initDashboard() {
    const user = MockApp.requireRole("student");
    if (!user) return;

    const state = MockApp.getState();
    const programMap = state.programMaps?.[user.program];
    const courses = typeof MockApp.getStudentEffectiveCourses === "function"
        ? MockApp.getStudentEffectiveCourses(state, user)
        : (programMap?.courses || []);

    document.getElementById("dashFullName").textContent = MockApp.formatFullName(user);
    document.getElementById("dashProgram").textContent = user.program;
    document.getElementById("dashProgramFull").textContent = programMap?.fullName
        || (user.program === "BSIT"
            ? "Bachelor of Science in Information Technology"
            : "Bachelor of Science in Computer Science");
    document.getElementById("dashCampus").textContent = user.campus;
    document.getElementById("dashStudentNo").textContent = user.studentNumber;
    document.getElementById("dashYearBlock").textContent = `${user.yearLevel} | Block: ${user.block}`;
    document.getElementById("dashStartDate").textContent = user.startDate || "N/A";
    document.getElementById("dashStudentType").textContent = user.isTransferee ? "Transferee" : "Regular";
    document.getElementById("dashSemester").textContent =
        `${state.currentSemester || "1st Semester"} (SY ${state.currentSchoolYear || "2025-2026"})`;
    document.getElementById("dashStatus").textContent = user.academicStatus || "Regular Standing";
    document.getElementById("dashHonors").textContent = user.honorsStanding || "To Be Evaluated";

    const treeLink = document.getElementById("openTreeLink");
    if (treeLink) {
        treeLink.href = `/Curriculum/Builder?program=${encodeURIComponent(user.program)}`;
    }

    document.getElementById("dashBriefCourses").innerHTML = courses.slice(0, 2)
        .map(c => `<li>${c.code} - ${c.name}</li>`).join("");

    document.getElementById("dashCurriculumList").innerHTML = courses.map(c => {
        const evalRes = MockApp.evaluateCourseNode(user, c, courses);
        const snapshotNote = c.removedFromProgram ? " • Preserved passed course" : "";
        return `
            <div style="border: 1px solid #999; padding: 12px; display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <strong>${c.name}</strong><br />
                    <small>${c.code} • Units: ${Number(c.lec) + Number(c.lab)}.0 (${c.lab} LAB, ${c.lec} LEC) • Prereq: ${c.prereq || "None"}${snapshotNote}</small><br />
                    <small><em>${evalRes.reason}</em></small>
                </div>
                <div><strong>[${evalRes.status}]</strong></div>
            </div>
        `;
    }).join("");

    const activeAnnouncements = (state.announcements || []).filter(a => typeof a === "string" || !a.archived);
    document.getElementById("dashAnnouncements").innerHTML = activeAnnouncements
        .map(a => typeof a === "string"
            ? `<li>${a}</li>`
            : `<li><strong>${a.title}</strong> <small>(${a.date})</small><br />${a.body}</li>`)
        .join("");
}

initDashboard();
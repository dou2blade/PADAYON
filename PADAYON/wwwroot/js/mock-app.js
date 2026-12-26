const MockApp = {
    STORAGE_KEY: 'padayon_state_v7',

    defaultState: {
        currentUserEmail: null,
        currentSemester: '1st Semester',
        currentSchoolYear: '2025-2026',
        enrollmentOpen: false,

        accounts: [
            {
                role: 'student',
                firstName: 'Juan', middleName: 'Reyes', lastName: 'Dela Cruz',
                email: 'student@iskolarngbayan.pup.edu.ph', password: 'Password123',
                studentNumber: '2024-00481-MN-0', campus: 'Manila (PUP)',
                college: 'CCIS', program: 'BSCS', yearLevel: '2nd', block: '2',
                startDate: '08-21-2024',
                academicStatus: 'Has Failed Subject (COMP 002)', honorsStanding: 'Not Eligible',
                isTransferee: false,
                passedCourseCodes: ['COMP 001'],
                failedCourseCodes: ['COMP 002'],
                enrolledCourseCodes: [],
                enrollmentConfirmed: false,
                passedCourseSnapshot: [
                    { code: 'COMP 001', name: 'Introduction to Computing', units: 3, prereq: 'None', year: 1, semester: '1st Semester', type: 'LEC' }
                ]
            },
            {
                role: 'admin',
                firstName: 'Marco', middleName: 'Santos', lastName: 'Lim',
                email: 'ccis.admin@pup.edu.ph', password: 'AdminPassword123',
                employeeId: 'CCIS-ADM-01', campus: 'Manila (PUP)',
                college: 'CCIS', department: 'College of Computer and Information Science (Admin)'
            },
            {
                role: 'registrar',
                firstName: 'Elena', middleName: 'Mendoza', lastName: 'Ramos',
                email: 'registrar@pup.edu.ph', password: 'RegPassword123',
                employeeId: 'REG-2020-001', campus: 'Manila (PUP)',
                college: 'ALL', department: 'Office of the University Registrar'
            }
        ],

        programMaps: {
            BSCS: {
                program: 'BSCS',
                fullName: 'Bachelor of Science in Computer Science',
                college: 'CCIS',
                courses: [
                    { id: 'cs-1', year: 1, semester: '1st Semester', type: 'LEC', code: 'COMP 001', name: 'Introduction to Computing', units: 3, prereq: 'None' },
                    { id: 'cs-2', year: 1, semester: '1st Semester', type: 'LEC', code: 'COMP 002', name: 'Computer Programming 1', units: 3, prereq: 'None' },
                    { id: 'cs-3', year: 1, semester: '2nd Semester', type: 'LEC', code: 'COMP 003', name: 'Computer Programming 2', units: 3, prereq: 'COMP 002' },
                    { id: 'cs-4', year: 2, semester: '1st Semester', type: 'LEC', code: 'COSC 201', name: 'Data Structures and Algorithms', units: 3, prereq: 'COMP 001' },
                    { id: 'cs-5', year: 3, semester: 'Summer Term (OJT)', type: 'LAB', code: 'COSC 306', name: 'Practicum / OJT (240 hrs)', units: 3, prereq: 'COSC 201' }
                ]
            },
            BSIT: {
                program: 'BSIT',
                fullName: 'Bachelor of Science in Information Technology',
                college: 'CCIS',
                courses: [
                    { id: 'it-1', year: 1, semester: '1st Semester', type: 'LEC', code: 'INTE 101', name: 'Introduction to Computing', units: 3, prereq: 'None' },
                    { id: 'it-2', year: 1, semester: '2nd Semester', type: 'LEC', code: 'INTE 102', name: 'Computer Programming', units: 3, prereq: 'INTE 101' },
                    { id: 'it-3', year: 3, semester: 'Summer Term (OJT)', type: 'LAB', code: 'ITEC 399', name: 'Industry Immersion / OJT', units: 3, prereq: 'INTE 102' }
                ]
            }
        },

        announcements: [
            { id: 'ann-2', title: 'Enrollment Schedule Notice', body: 'Wait for the Registrar to open the enrollment period.', date: '2026-12-10', archived: false },
            { id: 'ann-1', title: 'SY 2025-2026 Orientation', body: 'CCIS orientation completed.', date: '2026-08-15', archived: true }
        ],

        supportTickets: []
    },

    getState() {
        const raw = localStorage.getItem(this.STORAGE_KEY);
        if (!raw) {
            this.saveState(this.defaultState);
            return structuredClone(this.defaultState);
        }

        const state = JSON.parse(raw);
        let migrated = false;
        const migrateCourses = courses => {
            (courses || []).forEach(course => {
                const hasLegacyHours = course.lec !== undefined || course.lab !== undefined;
                const type = course.type === 'LAB' || course.type === 'LEC'
                    ? course.type
                    : Number(course.lab || 0) > 0 && Number(course.lec || 0) === 0 ? 'LAB' : 'LEC';
                const units = course.units !== undefined && course.units !== null && Number.isFinite(Number(course.units))
                    ? Number(course.units)
                    : Number(course.lec || 0) + Number(course.lab || 0);

                if (hasLegacyHours || course.type !== type || course.units !== units) {
                    course.type = type;
                    course.units = units;
                    delete course.lec;
                    delete course.lab;
                    migrated = true;
                }
            });
        };

        (state.accounts || []).forEach(account => migrateCourses(account.passedCourseSnapshot));
        Object.values(state.programMaps || {}).forEach(program => migrateCourses(program.courses));
        if (migrated) this.saveState(state);
        return state;
    },

    saveState(state) {
        localStorage.setItem(this.STORAGE_KEY, JSON.stringify(state));
    },

    resetAppData() {
        localStorage.removeItem(this.STORAGE_KEY);
        window.location.href = '/Account/Login';
    },

    formatFullName(u) {
        return u ? [u.firstName, u.middleName, u.lastName].map(s => (s || '').trim()).filter(Boolean).join(' ') : '';
    },

    getActiveUser(state = this.getState()) {
        if (!state.currentUserEmail) return null;
        return state.accounts.find(a => a.email.toLowerCase() === state.currentUserEmail.toLowerCase()) || null;
    },

    isStaff(user) {
        return Boolean(user && (user.role === 'admin' || user.role === 'registrar'));
    },

    requireRole(expectedRole = null) {
        const user = this.getActiveUser();
        if (!user) {
            window.location.href = (expectedRole === 'admin' || expectedRole === 'registrar' || expectedRole === 'staff')
                ? '/Account/AdminLogin'
                : '/Account/Login';
            return null;
        }
        if (expectedRole === 'staff' && !this.isStaff(user)) {
            window.location.href = '/Home/Dashboard';
            return null;
        }
        if (expectedRole && expectedRole !== 'staff' && user.role !== expectedRole) {
            window.location.href = this.isStaff(user) ? '/Home/RegistrarDashboard' : '/Home/Dashboard';
            return null;
        }
        return user;
    },

    loginStudent(email, password) {
        const state = this.getState();
        const normEmail = (email || '').trim().toLowerCase();
        const acc = state.accounts.find(
            a => a.role === 'student' && a.email.toLowerCase() === normEmail && a.password === password
        );
        if (!acc) return { ok: false, message: 'Invalid student email or password.' };
        state.currentUserEmail = acc.email;
        this.saveState(state);
        window.location.href = '/Home/Dashboard';
        return { ok: true };
    },

    loginAdmin(email, password) {
        const state = this.getState();
        const normEmail = (email || '').trim().toLowerCase();
        const acc = state.accounts.find(
            a => (a.role === 'admin' || a.role === 'registrar')
                && a.email.toLowerCase() === normEmail
                && a.password === password
        );
        if (!acc) return { ok: false, message: 'Invalid Registrar/Admin credentials.' };
        state.currentUserEmail = acc.email;
        this.saveState(state);
        window.location.href = '/Home/RegistrarDashboard';
        return { ok: true };
    },

    logout() {
        const state = this.getState();
        const user = this.getActiveUser(state);
        const isStaff = this.isStaff(user);
        state.currentUserEmail = null;
        this.saveState(state);
        window.location.href = isStaff ? '/Account/AdminLogin' : '/Account/Login';
    },

    setAcademicTerm(semester, schoolYear) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!actor || actor.role !== 'registrar') return { ok: false, message: 'Registrar only.' };
        state.currentSemester = semester;
        state.currentSchoolYear = schoolYear.trim();
        this.saveState(state);
        return { ok: true };
    },

    setEnrollmentOpen(isOpen) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!actor || actor.role !== 'registrar') return { ok: false, message: 'Registrar only.' };
        state.enrollmentOpen = Boolean(isOpen);
        this.saveState(state);
        return { ok: true };
    },

    evaluateCourseNode(student, course, allCourses) {
        const passed = new Set((student.passedCourseCodes || []).map(c => c.toUpperCase()));
        const failed = new Set((student.failedCourseCodes || []).map(c => c.toUpperCase()));
        const enrolled = new Set((student.enrolledCourseCodes || []).map(c => c.toUpperCase()));
        const codeUpper = course.code.toUpperCase();

        if (passed.has(codeUpper)) {
            return { status: 'PASSED', reason: student.isTransferee ? 'Credited / Passed' : 'Subject Passed' };
        }
        if (enrolled.has(codeUpper)) {
            return { status: 'TAKING', reason: student.enrollmentConfirmed ? 'Currently Enrolled (Confirmed)' : 'Currently Enrolled (Pending Confirmation)' };
        }

        const prereqs = (course.prereq || '')
            .split(',').map(p => p.trim()).filter(p => p && p.toLowerCase() !== 'none');

        if (prereqs.length) {
            const failedPrereqs = prereqs.filter(p => failed.has(p.toUpperCase()));
            if (failedPrereqs.length) {
                return { status: 'BLOCKED', reason: `Prerequisite failed: ${failedPrereqs.join(', ')}` };
            }
            const missing = prereqs.filter(p => !passed.has(p.toUpperCase()));
            if (missing.length) {
                return { status: 'BLOCKED', reason: `Prerequisite not yet passed: ${missing.join(', ')}` };
            }
        }

        if (failed.has(codeUpper)) {
            return { status: 'ELIGIBLE', reason: 'Failed previously — Eligible to retake' };
        }

        return { status: 'ELIGIBLE', reason: prereqs.length ? `Prerequisites passed: ${prereqs.join(', ')}` : 'No prerequisites' };
    },

    setStudentEnrollment(courseCode, enroll) {
        const state = this.getState();
        const student = this.getActiveUser(state);
        if (!student || student.role !== 'student') return { ok: false, message: 'Unauthorized.' };
        if (!state.enrollmentOpen) return { ok: false, message: 'Enrollment period is closed.' };
        if (student.enrollmentConfirmed) return { ok: false, message: 'Enrollment is confirmed and locked.' };

        const upper = courseCode.toUpperCase();
        const set = new Set((student.enrolledCourseCodes || []).map(c => c.toUpperCase()));
        if (enroll) set.add(upper); else set.delete(upper);
        student.enrolledCourseCodes = [...set];
        this.saveState(state);
        return { ok: true };
    },

    confirmStudentEnrollment() {
        const state = this.getState();
        const student = this.getActiveUser(state);
        if (!student || student.role !== 'student') return { ok: false, message: 'Unauthorized.' };
        student.enrollmentConfirmed = true;
        this.saveState(state);
        return { ok: true };
    },

    staffEnrollStudent(studentEmail, courseCode, enroll) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!this.isStaff(actor)) return { ok: false, message: 'Staff only.' };
        if (state.enrollmentOpen) return { ok: false, message: 'Close enrollment period before manual override.' };

        const student = state.accounts.find(a => a.email === studentEmail && a.role === 'student');
        if (!student) return { ok: false, message: 'Student not found.' };

        const set = new Set((student.enrolledCourseCodes || []).map(c => c.toUpperCase()));
        const upper = courseCode.toUpperCase();
        if (enroll) set.add(upper); else set.delete(upper);
        student.enrolledCourseCodes = [...set];
        this.saveState(state);
        return { ok: true };
    },

    upsertProgramCourse(program, course) {
        const state = this.getState();
        if (!this.isStaff(this.getActiveUser(state))) return { ok: false, message: 'Staff only.' };
        const map = state.programMaps[program];
        if (!map) return { ok: false, message: 'Invalid program.' };

        if (course.id) {
            const i = map.courses.findIndex(c => c.id === course.id);
            if (i > -1) map.courses[i] = { ...map.courses[i], ...course };
        } else {
            map.courses.push({ ...course, id: `${program.toLowerCase()}-${Date.now()}` });
        }
        this.saveState(state);
        return { ok: true };
    },

    deleteProgramCourse(program, courseId) {
        const state = this.getState();
        if (!this.isStaff(this.getActiveUser(state))) return;
        const map = state.programMaps[program];
        if (!map) return;
        map.courses = map.courses.filter(c => c.id !== courseId);
        this.saveState(state);
    },

    getStudentEffectiveCourses(state, student) {
        const progCourses = state.programMaps[student.program]?.courses || [];
        const byCode = new Map(progCourses.map(c => [c.code.toUpperCase(), c]));
        (student.passedCourseSnapshot || []).forEach(snap => {
            const key = snap.code.toUpperCase();
            if (!byCode.has(key)) byCode.set(key, { ...snap, removedFromProgram: true });
        });
        return [...byCode.values()];
    },

    updateStudentRecord(studentEmail, updates) {
        const state = this.getState();
        if (!this.isStaff(this.getActiveUser(state))) return { ok: false, message: 'Staff only.' };
        const student = state.accounts.find(a => a.email === studentEmail && a.role === 'student');
        if (!student) return { ok: false, message: 'Student not found.' };
        Object.assign(student, updates);
        this.saveState(state);
        return { ok: true };
    },

    setStudentCourseTag(studentEmail, courseCode, tag) {
        const state = this.getState();
        if (!this.isStaff(this.getActiveUser(state))) return;
        const student = state.accounts.find(a => a.email === studentEmail && a.role === 'student');
        if (!student) return;

        const upper = courseCode.toUpperCase();
        student.passedCourseCodes = (student.passedCourseCodes || []).filter(c => c.toUpperCase() !== upper);
        student.failedCourseCodes = (student.failedCourseCodes || []).filter(c => c.toUpperCase() !== upper);

        if (tag === 'passed') {
            student.passedCourseCodes.push(upper);
            const progCourse = (state.programMaps[student.program]?.courses || []).find(c => c.code.toUpperCase() === upper);
            student.passedCourseSnapshot = student.passedCourseSnapshot || [];
            if (progCourse && !student.passedCourseSnapshot.some(x => x.code.toUpperCase() === upper)) {
                student.passedCourseSnapshot.push({ ...progCourse });
            }
        } else if (tag === 'failed') {
            student.failedCourseCodes.push(upper);
        }
        this.saveState(state);
    },

    updateAdminProfile({ firstName, middleName, lastName, campus, department }) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!this.isStaff(actor)) return;
        if (firstName) actor.firstName = firstName.trim();
        actor.middleName = (middleName || '').trim();
        if (lastName) actor.lastName = lastName.trim();
        if (campus) actor.campus = campus.trim();
        if (department) actor.department = department.trim();
        this.saveState(state);
    },

    upsertAnnouncement({ id, title, body, date }) {
        const state = this.getState();
        if (!this.isStaff(this.getActiveUser(state))) return;
        if (id) {
            const ann = state.announcements.find(a => a.id === id);
            if (ann) Object.assign(ann, { title, body, date });
        } else {
            state.announcements.unshift({ id: 'ann-' + Date.now(), title, body, date, archived: false });
        }
        this.saveState(state);
    },

    toggleArchiveAnnouncement(id) {
        const state = this.getState();
        if (!this.isStaff(this.getActiveUser(state))) return;
        const ann = state.announcements.find(a => a.id === id);
        if (ann) ann.archived = !ann.archived;
        this.saveState(state);
    },

    createTicket({ subject, message }) {
        
        const state = this.getState();
        const student = this.getActiveUser(state);
        if (!student || student.role !== 'student') return { ok: false, message: 'Students only.' };
        
        state.supportTickets.unshift({
            id: 'TKT-' + Date.now().toString().slice(-5),
            college: 'CCIS',
            stage: 'CCIS_ADMIN',
            status: 'OPEN',
            studentEmail: student.email,
            studentName: this.formatFullName(student),
            studentNumber: student.studentNumber,
            category: category || 'Support',
            subject: subject.trim(),
            message: message.trim(),
            createdAt: new Date().toLocaleString(),
            resolvedAt: null,
            replies: []
        });
        this.saveState(state);
        return { ok: true };
    },

    escalateTicketToRegistrar(ticketId, note) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!actor || actor.role !== 'admin') return;
        const t = state.supportTickets.find(x => x.id === ticketId && x.status === 'OPEN');
        if (!t) return;
        t.stage = 'REGISTRAR';
        t.replies.push({
            author: `${this.formatFullName(actor)} (CCIS Admin)`,
            text: `Escalated to Registrar: ${note || 'Requires registrar action.'}`,
            at: new Date().toLocaleString()
        });
        this.saveState(state);
    },

    replyTicket(ticketId, text) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!this.isStaff(actor)) return;
        const t = state.supportTickets.find(x => x.id === ticketId);
        if (!t) return;
        t.replies.push({
            author: `${this.formatFullName(actor)} (${actor.role === 'registrar' ? 'Registrar' : 'CCIS Admin'})`,
            text: text.trim(),
            at: new Date().toLocaleString()
        });
        this.saveState(state);
    },

    resolveTicket(ticketId) {
        const state = this.getState();
        const actor = this.getActiveUser(state);
        if (!this.isStaff(actor)) return;
        const t = state.supportTickets.find(x => x.id === ticketId);
        if (!t) return;
        t.status = 'RESOLVED';
        t.resolvedAt = new Date().toLocaleString();
        this.saveState(state);
    },

    getMapCourseTag(student, course, allCourses) {
        const ev = this.evaluateCourseNode(student, course, allCourses);
        if (ev.status === 'PASSED') return 'PASSED';
        if (ev.status === 'TAKING') return 'TAKING';
        if (ev.status === 'BLOCKED') return 'BLOCKED';
        return 'ELIGIBLE';
    }
};
const MockApp = {
    STORAGE_KEY: 'padayon_mock_state_v5',

    defaultState: {
        currentUserEmail: null,
        accounts: [
            // Scenario 1 Sample: Regular student with a failed subject (COSC 102)
            {
                role: 'student',
                firstName: 'Juan',
                middleName: 'Reyes',
                lastName: 'Dela Cruz',
                email: 'student@iskolarngbayan.pup.edu.ph',
                password: 'Password123',
                studentNumber: '2024-00481-MN-0',
                campus: 'Manila (PUP)',
                program: 'BSCS',
                yearLevel: '2nd',
                block: '2',
                startDate: '08-21-2024',
                academicStatus: 'Has Failed Subject (COSC 102)',
                honorsStanding: 'Not Eligible (Failed Course)',
                isTransferee: false,
                passedCourseCodes: ['COSC 101', 'MATH 101'],
                failedCourseCodes: ['COSC 102']
            },
            // Scenario 2 Sample: Transferee student
            {
                role: 'student',
                firstName: 'Maria',
                middleName: '',
                lastName: 'Santos',
                email: 'maria.santos@pup.edu.ph',
                password: 'TestUser456',
                studentNumber: '2023-01192-MN-0',
                campus: 'Manila (PUP)',
                program: 'BSCS',
                yearLevel: '2nd',
                block: '1',
                startDate: '09-01-2025',
                academicStatus: 'Transferee - Credited Subjects Applied',
                honorsStanding: 'To Be Evaluated',
                isTransferee: true,
                passedCourseCodes: ['COSC 101', 'COSC 102', 'MATH 101'],
                failedCourseCodes: []
            },
            // Registrar / Admin Accounts
            {
                role: 'admin',
                firstName: 'Elena',
                middleName: 'Mendoza',
                lastName: 'Ramos',
                email: 'registrar@pup.edu.ph',
                password: 'AdminPassword123',
                employeeId: 'REG-2020-001',
                campus: 'Manila (PUP)',
                department: 'Office of the University Registrar'
            }
        ],
        maps: [
            {
                id: 'map-bscs-main',
                assignedStudentEmail: 'student@iskolarngbayan.pup.edu.ph',
                assignedStudentName: 'Juan Reyes Dela Cruz',
                assignedStudentNo: '2024-00481-MN-0',
                program: 'BSCS',
                fullName: 'Bachelor of Science in Computer Science',
                sy: '25-26',
                sem: '1st',
                status: 'APPROVED',
                active: true,
                courses: [
                    { id: 'c1', semester: '1st Semester', code: 'COSC 101', name: 'Introduction to Computing', lec: 2, lab: 1, prereq: 'None' },
                    { id: 'c2', semester: '1st Semester', code: 'MATH 101', name: 'Calculus and Analytic Geometry', lec: 3, lab: 0, prereq: 'None' },
                    { id: 'c3', semester: '1st Semester', code: 'COSC 102', name: 'Computer Programming 1', lec: 2, lab: 1, prereq: 'COSC 101' },
                    { id: 'c4', semester: '2nd Semester', code: 'COSC 103', name: 'Computer Programming 2', lec: 2, lab: 1, prereq: 'COSC 102' },
                    { id: 'c5', semester: '2nd Semester', code: 'STAT 023', name: 'Probability and Statistics for CS/IT', lec: 3, lab: 0, prereq: 'MATH 101' },
                    { id: 'c6', semester: '3rd Semester', code: 'COSC 201', name: 'Data Structures and Algorithms', lec: 2, lab: 1, prereq: 'COSC 103' },
                    { id: 'c7', semester: '4th Semester', code: 'COSC 203', name: 'Design and Analysis of Algorithms', lec: 2, lab: 3, prereq: 'COSC 201, STAT 023' }
                ]
            },
            {
                id: 'map-transferee',
                assignedStudentEmail: 'maria.santos@pup.edu.ph',
                assignedStudentName: 'Maria Santos',
                assignedStudentNo: '2023-01192-MN-0',
                program: 'BSCS',
                fullName: 'Bachelor of Science in Computer Science',
                sy: '25-26',
                sem: '1st',
                status: 'APPROVED',
                active: true,
                courses: [
                    { id: 't1', semester: '1st Semester', code: 'COSC 101', name: 'Introduction to Computing', lec: 2, lab: 1, prereq: 'None' },
                    { id: 't2', semester: '1st Semester', code: 'MATH 101', name: 'Calculus and Analytic Geometry', lec: 3, lab: 0, prereq: 'None' },
                    { id: 't3', semester: '1st Semester', code: 'COSC 102', name: 'Computer Programming 1', lec: 2, lab: 1, prereq: 'COSC 101' },
                    { id: 't4', semester: '2nd Semester', code: 'COSC 103', name: 'Computer Programming 2', lec: 2, lab: 1, prereq: 'COSC 102' },
                    { id: 't5', semester: '2nd Semester', code: 'STAT 023', name: 'Probability and Statistics for CS/IT', lec: 3, lab: 0, prereq: 'MATH 101' },
                    { id: 't6', semester: '3rd Semester', code: 'COSC 201', name: 'Data Structures and Algorithms', lec: 2, lab: 1, prereq: 'COSC 103' }
                ]
            }
        ],
        announcements: [
            'Enrollment for 2nd Semester SY 2025-2026 opens soon.',
            'Transferee crediting evaluation is handled by the Office of the Registrar.',
            'Failed prerequisite subjects block enrollment in dependent courses.'
        ]
    },

    getState() {
        const raw = localStorage.getItem(this.STORAGE_KEY);
        if (!raw) {
            this.saveState(this.defaultState);
            return structuredClone(this.defaultState);
        }
        return JSON.parse(raw);
    },

    saveState(state) {
        localStorage.setItem(this.STORAGE_KEY, JSON.stringify(state));
    },

    resetDemoData() {
        localStorage.removeItem(this.STORAGE_KEY);
        window.location.href = '/Account/Login';
    },

    formatFullName(user) {
        if (!user) return '';
        return [user.firstName, user.middleName, user.lastName]
            .map(p => (p || '').trim()).filter(Boolean).join(' ');
    },

    getActiveUser(state = this.getState()) {
        if (!state.currentUserEmail) return null;
        return state.accounts.find(a => a.email.toLowerCase() === state.currentUserEmail.toLowerCase()) || null;
    },

    requireRole(expectedRole = null) {
        const user = this.getActiveUser();
        if (!user) {
            window.location.href = expectedRole === 'admin' ? '/Account/AdminLogin' : '/Account/Login';
            return null;
        }
        if (expectedRole && user.role !== expectedRole) {
            alert(`Access Denied: Restricted to ${expectedRole === 'student' ? 'Students' : 'Registrar/Admin'} only.`);
            window.location.href = user.role === 'admin' ? '/Home/RegistrarDashboard' : '/Home/Dashboard';
            return null;
        }
        return user;
    },

    loginStudent(email, password) {
        const state = this.getState();
        const acc = state.accounts.find(
            a => a.role === 'student' && a.email.toLowerCase() === (email || '').trim().toLowerCase() && a.password === password
        );
        if (!acc) return { ok: false, message: 'Invalid student email or password.' };
        state.currentUserEmail = acc.email;
        this.saveState(state);
        window.location.href = '/Home/Dashboard';
        return { ok: true };
    },

    loginAdmin(email, password) {
        const state = this.getState();
        const acc = state.accounts.find(
            a => a.role === 'admin' && a.email.toLowerCase() === (email || '').trim().toLowerCase() && a.password === password
        );
        if (!acc) return { ok: false, message: 'Invalid Registrar/Admin credentials.' };
        state.currentUserEmail = acc.email;
        this.saveState(state);
        window.location.href = '/Home/RegistrarDashboard';
        return { ok: true };
    },

    register({ firstName, middleName, lastName, studentNumber, email, password, program }) {
        const state = this.getState();
        const normEmail = (email || '').trim().toLowerCase();
        const normStudNo = (studentNumber || '').trim();

        if (!firstName.trim() || !lastName.trim()) {
            return { ok: false, message: 'First Name and Last Name are required.' };
        }
        if (state.accounts.some(a => a.email.toLowerCase() === normEmail)) {
            return { ok: false, message: 'Email already exists.' };
        }
        if (state.accounts.some(a => (a.studentNumber || '').toLowerCase() === normStudNo.toLowerCase())) {
            return { ok: false, message: 'Student Number already exists.' };
        }

        const newStudent = {
            role: 'student',
            firstName: firstName.trim(),
            middleName: (middleName || '').trim(),
            lastName: lastName.trim(),
            studentNumber: normStudNo,
            email: normEmail,
            password,
            campus: 'Manila (PUP)',
            program: program || 'BSCS',
            yearLevel: '1st',
            block: '1',
            startDate: '09-01-2025',
            academicStatus: 'Regular Standing',
            honorsStanding: 'To Be Evaluated',
            isTransferee: false,
            passedCourseCodes: [],
            failedCourseCodes: []
        };

        state.accounts.push(newStudent);
        state.currentUserEmail = newStudent.email;
        this.saveState(state);
        window.location.href = '/Home/Dashboard';
        return { ok: true };
    },

    logout() {
        const state = this.getState();
        const user = this.getActiveUser(state);
        const isAdmin = user && user.role === 'admin';
        state.currentUserEmail = null;
        this.saveState(state);
        window.location.href = isAdmin ? '/Account/AdminLogin' : '/Account/Login';
    },

    // Evaluates a course node for a given student:
    // returns { status: 'PASSED' | 'FAILED' | 'ELIGIBLE' | 'BLOCKED', reason: string, missingPrereqs: string[], failedPrereqs: string[] }
    evaluateCourseNode(student, course, allCourses) {
        const passed = new Set((student.passedCourseCodes || []).map(c => c.toUpperCase()));
        const failed = new Set((student.failedCourseCodes || []).map(c => c.toUpperCase()));
        const codeUpper = course.code.toUpperCase();

        if (passed.has(codeUpper)) {
            return {
                status: 'PASSED',
                reason: student.isTransferee
                    ? 'Tagged as PASSED (Credited from prior school)'
                    : 'Subject Passed',
                missingPrereqs: [],
                failedPrereqs: []
            };
        }

        if (failed.has(codeUpper)) {
            return {
                status: 'FAILED',
                reason: 'Subject Failed — Must retake before unlocking dependent subjects',
                missingPrereqs: [],
                failedPrereqs: [course.code]
            };
        }

        const prereqList = (course.prereq || '')
            .split(',')
            .map(p => p.trim())
            .filter(p => p && p.toLowerCase() !== 'none');

        if (prereqList.length === 0) {
            return {
                status: 'ELIGIBLE',
                reason: 'Available to take (No prerequisites)',
                missingPrereqs: [],
                failedPrereqs: []
            };
        }

        const failedPrereqs = [];
        const missingPrereqs = [];

        // Recursive check so if A fails, B (prereq A) is failed and C (prereq B) is blocked
        const isPrereqPassedRecursive = (reqCode, visited = new Set()) => {
            const upper = reqCode.toUpperCase();
            if (visited.has(upper)) return false;
            visited.add(upper);

            if (passed.has(upper)) return true;
            if (failed.has(upper)) return false;

            const parentCourse = allCourses.find(c => c.code.toUpperCase() === upper);
            if (!parentCourse) return false;

            const parentReqs = (parentCourse.prereq || '')
                .split(',').map(x => x.trim()).filter(x => x && x.toLowerCase() !== 'none');
            return parentReqs.every(pr => isPrereqPassedRecursive(pr, visited));
        };

        prereqList.forEach(req => {
            if (failed.has(req.toUpperCase())) {
                failedPrereqs.push(req);
            } else if (!isPrereqPassedRecursive(req)) {
                missingPrereqs.push(req);
            }
        });

        if (failedPrereqs.length > 0) {
            return {
                status: 'BLOCKED',
                reason: `Cannot take: Prerequisite failed (${failedPrereqs.join(', ')})`,
                missingPrereqs,
                failedPrereqs
            };
        }

        if (missingPrereqs.length > 0) {
            return {
                status: 'BLOCKED',
                reason: `Cannot take: Prerequisite(s) not yet passed (${missingPrereqs.join(', ')})`,
                missingPrereqs,
                failedPrereqs
            };
        }

        return {
            status: 'ELIGIBLE',
            reason: `Eligible to take (All prerequisites passed: ${prereqList.join(', ')})`,
            missingPrereqs: [],
            failedPrereqs: []
        };
    },

    // REGISTRAR-ONLY: Set a student's course status ('passed', 'failed', or 'none')
    setStudentCourseStatus(studentEmail, courseCode, status) {
        const state = this.getState();
        const admin = this.getActiveUser(state);
        if (!admin || admin.role !== 'admin') return;

        const student = state.accounts.find(a => a.email === studentEmail && a.role === 'student');
        if (!student) return;

        student.passedCourseCodes = (student.passedCourseCodes || []).filter(c => c.toUpperCase() !== courseCode.toUpperCase());
        student.failedCourseCodes = (student.failedCourseCodes || []).filter(c => c.toUpperCase() !== courseCode.toUpperCase());

        if (status === 'passed') {
            student.passedCourseCodes.push(courseCode);
        } else if (status === 'failed') {
            student.failedCourseCodes.push(courseCode);
        }

        this.saveState(state);
    },

    setStudentTransfereeStatus(studentEmail, isTransferee) {
        const state = this.getState();
        const admin = this.getActiveUser(state);
        if (!admin || admin.role !== 'admin') return;

        const student = state.accounts.find(a => a.email === studentEmail && a.role === 'student');
        if (!student) return;

        student.isTransferee = Boolean(isTransferee);
        if (student.isTransferee && student.academicStatus === 'Regular Standing') {
            student.academicStatus = 'Transferee';
        }
        this.saveState(state);
    },

    createMap({ studentEmail, program, semester, mode }) {
        const state = this.getState();
        const admin = this.getActiveUser(state);
        if (!admin || admin.role !== 'admin') return;

        const student = state.accounts.find(a => a.role === 'student' && a.email === studentEmail);
        const newId = 'map-' + Date.now();
        const courses = mode === 'Suggested' ? [
            { id: 'c-' + Date.now() + '1', semester: '1st Semester', code: 'COSC 101', name: 'Introduction to Computing', lec: 2, lab: 1, prereq: 'None' },
            { id: 'c-' + Date.now() + '2', semester: '1st Semester', code: 'MATH 101', name: 'Calculus', lec: 3, lab: 0, prereq: 'None' },
            { id: 'c-' + Date.now() + '3', semester: '2nd Semester', code: 'COSC 102', name: 'Computer Programming 1', lec: 2, lab: 1, prereq: 'COSC 101' },
            { id: 'c-' + Date.now() + '4', semester: '3rd Semester', code: 'COSC 103', name: 'Computer Programming 2', lec: 2, lab: 1, prereq: 'COSC 102' }
        ] : [];

        state.maps.unshift({
            id: newId,
            assignedStudentEmail: student ? student.email : '',
            assignedStudentName: student ? this.formatFullName(student) : 'General Template',
            assignedStudentNo: student ? student.studentNumber : 'N/A',
            program: program || 'BSCS',
            fullName: program === 'BSIT' ? 'Bachelor of Science in Information Technology' : 'Bachelor of Science in Computer Science',
            sy: '25-26',
            sem: semester.includes('2nd') ? '2nd' : '1st',
            status: 'APPROVED',
            active: false,
            courses
        });

        this.saveState(state);
        window.location.href = `/Curriculum/Builder?id=${newId}`;
    },

    upsertCourse(mapId, courseData) {
        const state = this.getState();
        const admin = this.getActiveUser(state);
        if (!admin || admin.role !== 'admin') return;

        const map = state.maps.find(m => m.id === mapId) || state.maps[0];
        if (!map) return;

        if (courseData.id) {
            const idx = map.courses.findIndex(c => c.id === courseData.id);
            if (idx > -1) map.courses[idx] = { ...map.courses[idx], ...courseData };
        } else {
            map.courses.push({ ...courseData, id: 'c-' + Date.now() });
        }
        this.saveState(state);
    },

    deleteCourse(mapId, courseId) {
        const state = this.getState();
        const admin = this.getActiveUser(state);
        if (!admin || admin.role !== 'admin') return;

        const map = state.maps.find(m => m.id === mapId) || state.maps[0];
        if (!map) return;
        map.courses = map.courses.filter(c => c.id !== courseId);
        this.saveState(state);
    },

    setActiveMap(mapId) {
        const state = this.getState();
        state.maps.forEach(m => m.active = (m.id === mapId));
        this.saveState(state);
    },

    deleteMap(mapId) {
        const state = this.getState();
        const admin = this.getActiveUser(state);
        if (!admin || admin.role !== 'admin') return;
        state.maps = state.maps.filter(m => m.id !== mapId);
        this.saveState(state);
    },

    updateProfile({ firstName, middleName, lastName, campus, program }) {
        const state = this.getState();
        const user = this.getActiveUser(state);
        if (!user) return;
        if (firstName) user.firstName = firstName.trim();
        user.middleName = (middleName || '').trim();
        if (lastName) user.lastName = lastName.trim();
        if (campus) user.campus = campus.trim();
        if (program && user.role === 'student') user.program = program;
        this.saveState(state);
    }
};
CREATE TABLE house (
    id      BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name    TEXT NOT NULL UNIQUE,
    founder TEXT NOT NULL,
    color1  TEXT NOT NULL,
    color2  TEXT NOT NULL
);

CREATE TABLE teacher (
    id       BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name     TEXT   NOT NULL,
    house_id BIGINT NOT NULL REFERENCES house (id)
);

CREATE TABLE student (
    id          BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        TEXT     NOT NULL,
    house_id    BIGINT   NOT NULL REFERENCES house (id),
    school_year SMALLINT NOT NULL CHECK (school_year BETWEEN 1 AND 7)
);

CREATE TABLE course (
    id          BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        TEXT     NOT NULL,
    school_year SMALLINT NOT NULL CHECK (school_year BETWEEN 1 AND 7),
    teacher_id  BIGINT   NOT NULL REFERENCES teacher (id)   -- RESTRICT: a teacher with courses cannot be deleted
);

CREATE TABLE course_student (
    course_id  BIGINT NOT NULL REFERENCES course (id)  ON DELETE CASCADE,
    student_id BIGINT NOT NULL REFERENCES student (id) ON DELETE CASCADE,
    PRIMARY KEY (course_id, student_id)
);

CREATE INDEX idx_teacher_house        ON teacher (house_id);
CREATE INDEX idx_student_house        ON student (house_id);
CREATE INDEX idx_course_teacher       ON course (teacher_id);
CREATE INDEX idx_course_student_stud  ON course_student (student_id);

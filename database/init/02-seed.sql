INSERT INTO house (name, founder, color1, color2) VALUES
    ('Gryffindor', 'Godric Gryffindor', 'scarlet', 'gold'),
    ('Slytherin',  'Salazar Slytherin',  'green',   'silver'),
    ('Ravenclaw',  'Rowena Ravenclaw',   'blue',    'bronze'),
    ('Hufflepuff', 'Helga Hufflepuff',   'yellow',  'black');

INSERT INTO teacher (name, house_id) VALUES
    ('Minerva McGonagall', 1),
    ('Severus Snape',      2),
    ('Filius Flitwick',    3),
    ('Pomona Sprout',      4);

INSERT INTO student (name, house_id, school_year) VALUES
    ('Harry Potter',    1, 5),
    ('Hermione Granger',1, 5),
    ('Ron Weasley',     1, 5),
    ('Draco Malfoy',    2, 5),
    ('Luna Lovegood',   3, 4),
    ('Cedric Diggory',  4, 6);

INSERT INTO course (name, school_year, teacher_id) VALUES
    ('Transfiguration', 5, 1),
    ('Potions',         5, 2),
    ('Charms',          4, 3),
    ('Herbology',       6, 4);

INSERT INTO course_student (course_id, student_id) VALUES
    (1, 1), (1, 2), (1, 3), (1, 4),
    (2, 1), (2, 2), (2, 4),
    (3, 5),
    (4, 6);

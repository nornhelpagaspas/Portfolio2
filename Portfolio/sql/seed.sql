-- =====================================================================
-- GhostAce portfolio — seed.sql  (sample data; edit to your REAL courses and projects)
-- BEFORE RUNNING: replace  YOUR-PROJECT-REF  with your Supabase project reference,
-- and make sure the 4 images exist in your PUBLIC bucket named  ghostace.
-- Safe to run more than once.
-- =====================================================================

insert into portfolio.course (code, title, description, units, year_level) values
 ('ITC101',  'Introduction to Computing',            'Hardware, software, networks and my first personal website.',          3, 1),
 ('PROG1',   'Computer Programming 1',               'Fundamentals of programming: variables, loops, methods and arrays.',    3, 1),
 ('DBMWEB1', 'Database Management and Web Systems',  'Relational design, SQL, ASP.NET Core MVC and Supabase (PostgreSQL).',   3, 2),
 ('NETW1',   'Networking 1',                         'Network basics. No project uploaded yet (a course MAY have none).',     3, 2)
on conflict (code) do nothing;

insert into portfolio.project (course_id, title, description, tech_stack, video_url, completed_on) values
 ((select id from portfolio.course where code='DBMWEB1'), 'Library System',
  'Borrow and return books with a transaction, search, validation and database error messages.',
  'ASP.NET Core MVC, PostgreSQL, Supabase', null, '2026-10-20'),
 ((select id from portfolio.course where code='DBMWEB1'), 'GhostAce Portfolio',
  'This very site: viewer and editor sides, repositories, one-transaction saves and regex validation.',
  'ASP.NET Core MVC, Npgsql, Supabase Storage', null, '2026-11-30'),
 ((select id from portfolio.course where code='PROG1'), 'Grade Calculator',
  'A console app that computes the weighted average of quizzes, labs and exams.',
  'C#, .NET Console', null, '2026-03-12'),
 ((select id from portfolio.course where code='ITC101'), 'Personal Website',
  'A one-page HTML and CSS introduction of myself.',
  'HTML, CSS', null, '2025-12-05')
on conflict (course_id, title) do nothing;

-- Images: the four Wuthering Waves pictures you upload to your public Supabase bucket.
insert into portfolio.project_image (project_id, image_url, sort_order) values
 ((select p.id from portfolio.project p where p.title='Library System'),    'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/rover.png',         0),
 ((select p.id from portfolio.project p where p.title='Library System'),    'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/shorekeeper.png',   1),
 ((select p.id from portfolio.project p where p.title='GhostAce Portfolio'),'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/hashin.png',         0),
 ((select p.id from portfolio.project p where p.title='GhostAce Portfolio'),'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/carthethyia.png',    1),
 ((select p.id from portfolio.project p where p.title='GhostAce Portfolio'),'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/rover.png',         2),
 ((select p.id from portfolio.project p where p.title='Grade Calculator'),  'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/shorekeeper.png',   0),
 ((select p.id from portfolio.project p where p.title='Personal Website'),  'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/carthethyia.png',    0),
 ((select p.id from portfolio.project p where p.title='Personal Website'),  'https://YOUR-PROJECT-REF.supabase.co/storage/v1/object/public/ghostace/hashin.png',         1)
on conflict (project_id, image_url) do nothing;

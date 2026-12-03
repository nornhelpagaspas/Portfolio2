-- =====================================================================
-- GhostAce portfolio — schema.sql
-- Run in Supabase: SQL Editor > New query > paste > Run
-- Re-runnable: it drops and recreates the three tables.
-- =====================================================================
create schema if not exists portfolio;

drop table if exists portfolio.project_image cascade;
drop table if exists portfolio.project       cascade;
drop table if exists portfolio.course        cascade;

-- ---------------------------------------------------------------------
-- COURSE  (the "one" side)
-- ---------------------------------------------------------------------
create table portfolio.course (
    id          integer generated always as identity,
    code        varchar(12)  not null,
    title       varchar(100) not null,
    description text         null,
    units       integer      not null default 3,
    year_level  integer      not null default 1,
    created_at  timestamptz  not null default now(),

    constraint pk_course             primary key (id),
    constraint uq_course_code        unique (code),
    constraint ck_course_units       check (units between 1 and 6),
    constraint ck_course_year_level  check (year_level between 1 and 4),
    constraint ck_course_code_format check (code ~ '^[A-Z]{2,6}[ -]?[0-9]{1,4}[A-Z]?$')
);

-- ---------------------------------------------------------------------
-- PROJECT  (many projects per course; has the video link)
-- ---------------------------------------------------------------------
create table portfolio.project (
    id           integer generated always as identity,
    course_id    integer      not null,
    title        varchar(100) not null,
    description  text         null,
    tech_stack   varchar(200) null,
    video_url    varchar(300) null,
    completed_on date         null,
    created_at   timestamptz  not null default now(),

    constraint pk_project              primary key (id),
    -- a course that still has projects cannot be deleted (-> error 23503)
    constraint fk_project_course       foreign key (course_id)
                                       references portfolio.course (id) on delete restrict,
    constraint uq_project_course_title unique (course_id, title),
    constraint ck_project_title_len    check (char_length(trim(title)) >= 3),
    constraint ck_project_video_url    check (video_url is null or video_url ~* '^(https?://)?(www\.)?(youtube\.com|youtu\.be)/')
);

-- ---------------------------------------------------------------------
-- PROJECT_IMAGE  (many images per project; stored as PUBLIC URLs, never files)
-- ---------------------------------------------------------------------
create table portfolio.project_image (
    id         integer generated always as identity,
    project_id integer      not null,
    image_url  varchar(500) not null,
    sort_order integer      not null default 0,

    constraint pk_project_image      primary key (id),
    -- deleting a project deletes its images
    constraint fk_image_project      foreign key (project_id)
                                     references portfolio.project (id) on delete cascade,
    -- the same URL twice in one project is refused (-> error 23505, the transaction rolls back)
    constraint uq_project_image_url  unique (project_id, image_url),
    constraint ck_image_url_http     check (image_url ~* '^https?://'),
    constraint ck_image_sort_order   check (sort_order >= 0)
);

create index ix_project_course_id       on portfolio.project (course_id);
create index ix_project_image_project_id on portfolio.project_image (project_id);

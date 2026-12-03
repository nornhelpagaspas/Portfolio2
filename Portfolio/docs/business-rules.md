# Part 3 — Business rules (matches sql/schema.sql exactly)

Read each relationship twice, once from each end.

| # | ENTITY 1      | may / must | verb       | number | ENTITY 2      |
|---|---------------|------------|------------|--------|---------------|
| 1 | COURSE        | may        | have       | many   | PROJECT       |
| 2 | PROJECT       | must       | belong to  | one    | COURSE        |
| 3 | PROJECT       | may        | have       | many   | PROJECT_IMAGE |
| 4 | PROJECT_IMAGE | must       | belong to  | one    | PROJECT       |

How they become SQL
- Rules 1–2: `project.course_id` is a foreign key, **NOT NULL** (must), `ON DELETE RESTRICT`.
- Rules 3–4: `project_image.project_id` is a foreign key, **NOT NULL** (must), `ON DELETE CASCADE`.
- A course with zero projects is allowed ("may"); a project with zero images is allowed ("may").

Supabase schema name: `portfolio`

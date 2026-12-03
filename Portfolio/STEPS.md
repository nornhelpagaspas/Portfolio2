# GhostAce Portfolio — Step by step

Project / repository name (required by the exam): **portfolio**  ·  Site brand: **GhostAce**  ·  Supabase schema: **portfolio**

## 0. Install once
- .NET SDK 8 (check with `dotnet --version`; if you have 9 or 10, edit `<TargetFramework>` in `portfolio.csproj`)
- Git, and VS Code or Visual Studio

## 1. Prepare the database (Supabase)
1. Open your existing Supabase project (free projects pause after 7 days: click **Restore** if paused).
2. **SQL Editor → New query**, paste all of `sql/schema.sql`, press **Run**. You now have schema `portfolio` with `course`, `project`, `project_image`.
3. Do NOT run `seed.sql` yet (it needs your image URLs, step 2).

## 2. Upload the pictures (public URLs)
1. Supabase → **Storage → New bucket** → name `ghostace` → turn **Public bucket ON** → Create.
2. Upload your four images with these exact file names: `rover.png`, `shorekeeper.png`, `hashin.png`, `carthethyia.png`.
3. Click a file → **Get URL**. It looks like `https://abcd1234.supabase.co/storage/v1/object/public/ghostace/rover.png`.
   The part `abcd1234` is your project reference.
4. Open `sql/seed.sql`, find-and-replace `YOUR-PROJECT-REF` with your project reference. Paste it in the SQL Editor and **Run**.
5. Edit the sample courses/projects in `seed.sql` to your real ones before running (or later in the Editor screens).

## 3. Connect the app to Supabase
1. Supabase → **Connect** (top bar) → **Session pooler** → copy the connection details.
2. Open a terminal in this folder and run (replace the values):
```
dotnet user-secrets set "ConnectionStrings:Portfolio" "Host=aws-0-xx.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.YOURREF;Password=YOUR_DB_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
dotnet user-secrets set "Editor:Password" "choose-a-password-for-the-editor"
```
   Secrets are stored outside the project, so **no password is ever committed** (extra credit).

## 4. Run it
```
dotnet restore
dotnet run
```
Open the https address shown. Check: Home, Courses, Projects, project page (gallery + video).
Click **Switch to EDITOR**, sign in with your editor password.

## 5. Add your YouTube video
Editor → Projects → Edit a project → paste a YouTube link in **Video link** → Save. The viewer page shows the player.

## 6. Create the GitHub repository
1. github.com → **New repository** → name **portfolio** → **Public** → Create (empty).
2. In this folder:
```
git init
git add .
git commit -m "GhostAce portfolio"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/portfolio.git
git push -u origin main
```
3. Check on GitHub that `sql/schema.sql` and `sql/seed.sql` are there and that no password appears in any file.

## 7. Fill in Part 3 of the exam paper
- Repository link: your GitHub URL
- Supabase schema name: `portfolio`
- Business rules: copy the table from `docs/business-rules.md`
- ERD: insert `docs/erd.png` (or redraw it by hand from `docs/erd.svg`)

## 8. Rehearse the oral presentation (10 minutes)
1. Open Supabase first (wake it up).
2. Viewer: Courses → a course → a project → images + video. Try the Projects search box.
3. Editor: add a course, add a project with 2 image URLs, edit its images, delete things.
4. **Rollback demo:** Editor → Projects → Add. Put the same image URL on two lines. Save. You get a message, and the project is NOT in the list (nothing saved).
5. **Error demos:**
   - 23505 unique: add a course with a code that already exists (e.g. DBMWEB1).
   - 23503 foreign key: delete a course that still has projects.
   - 23514 check: the forms already block bad values, so show it in Supabase SQL Editor:
     `update portfolio.course set units = 9 where id = 1;` and point at `ck_course_units`. In the app, the page handles it with `DbErrors.Describe`.
   - 404: open `/Courses/Details/9999`.
   - Unexpected: stop the database connection string (wrong password) to show the friendly error page.
6. Be ready to explain: the ERD, the business rules, why `RESTRICT` vs `CASCADE`, and one code path, e.g.
   `EditorProjectsController.Create → ImageUrlParser.Parse → ProjectRepository.AddAsync (transaction) → DbErrors.Describe`.

## Where each exam criterion lives
| Criterion | Files |
|---|---|
| Database design + ERD | `sql/schema.sql`, `sql/seed.sql`, `docs/` |
| MVC + data layer | `Data/*Repository.cs`, `Program.cs`, `Controllers/`, `Views/` |
| Transaction | `Data/ProjectRepository.cs` → `AddAsync`, `UpdateAsync` |
| Validation (3 regex) | `Validation/Patterns.cs` (image URL, YouTube, course code), `ImageUrlParser.cs`, `wwwroot/js/site.js` |
| Error handling | `Data/DbErrors.cs`, `DeleteConfirmed` in the editor controllers, `Program.cs` (status pages) |
| Creativity | Valorant-inspired theme in `wwwroot/css/site.css`, search box, card gallery |
| Extra credit | `AccountController`, `[Authorize]` on every editor controller, secrets not in repo |

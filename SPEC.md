# Club Events Platform
<!-- Exercise 2. Write the non-goals first. Every acceptance criterion must be checkable in under a minute.
     Keep these headings exactly as they are: the self-checks look for them by name.
     The full target is on the course site under Resources → The course project. -->

## Project option
<!-- One line: lab booking, study groups, club events, or the own project the lecturer approved. -->
Club events

## Goals
- Users can browse published club events and view their details, including date, location and available places.
- Club organizers can create and manage events, while registered users can sign up for events and cancel their registrations.

## Non-goals
- The application will not support online payments or paid event tickets.
- The application will not include private chat between users.
- The application will not provide a separate mobile application.

## Constraints
- The application must use a relational database to store users, clubs, events and registrations. Data must persist after the application restarts.
- Users must authenticate before accessing protected features. Passwords must be stored as secure hashes, never as plain text.
- Only club organizers can create, edit or cancel events belonging to their clubs. Regular members can only manage their own registrations.

## The model feature
<!-- Which model, which modality, and what it does for a user.
     Name three things or the check fails: the input it receives, the output it produces,
     and what happens when the model is slow, rate-limited or wrong. -->
- Model: Google Gemini API, used to generate event descriptions.
- Input: Event title, topic, target audience and optional keywords provided by the organizer.
- Output: A short event description that the organizer can review and edit before publishing.
- When it fails: The application shows an error message and allows the organizer to write the description manually. Generated descriptions are never published automatically.

## Auth
<!-- Local sign-in plus at least one provider. Say how an account signing in both ways stays one account. -->
- Local: Users can register and sign in with an email address and password. Passwords must be securely hashed using ASP.NET Core Identity password hashing and never stored in plain text.
- Provider: Users can sign in using their Google account through Google OAuth 2.0.
- Linking: A Google account can be linked to an existing local account after the user proves ownership of both accounts. The application must not create duplicate accounts when both sign-in methods belong to the same user.

## MCP tools
<!-- At least three tools your own MCP server exposes over this project's data.
     Each tool calls the same service functions the HTTP API calls, so the same rules apply.
     A description shorter than 20 characters is not a description. -->
| Tool | What it does | Who may call it |
| --- | --- | --- |
|  |  |  |
| Tool | What it does | Who may call it |
| --- | --- | --- |
| list_events | Returns a list of published club events with their dates, locations and available places. | Members and organizers |
| get_event_details | Returns detailed information about a specific event, including its organizer and remaining capacity. | Members and organizers |
| register_for_event | Registers the authenticated member for an event if available places remain and the member is not already registered. | Authenticated members |

## UI
<!-- Stack, and the three or more screens. The graded checklist lives in docs/UI.md. -->
- Stack: ASP.NET Core MVC with C#, Razor Views, HTML, CSS and Bootstrap. SQLite is used as the relational database with Entity Framework Core. Authentication uses ASP.NET Core Identity and Google OAuth.
- Screens:
  1. Login and registration – users can sign in with email and password or Google, and create an account.
  2. Events list – authenticated users can browse published events and see their dates, locations and available places.
  3. Event details – users can view full event information and register or cancel their registration.
  4. Organizer dashboard – club organizers can create, edit and manage events belonging to their clubs.

## Architecture
<!-- Exercise 3. One request traced through every layer, naming the file for each one,
     plus one place where your own code does not match this layering. -->

## Acceptance criteria
<!-- Every criterion carries an id. A test proves it by naming that id in its title, for example
     test('AC-3 a booking that overlaps another is refused with 409', ...).
     Say who acts, what they see, and what must be true in the database. -->
- [AC-1] A member who opens the events list sees all published events with their title, date, location and available places.
- [AC-2] A member who opens an event sees its full description, organizer, date, location and maximum capacity.
- [AC-3] A member who registers for an event with available places sees a confirmation message, and a registration record is created in the database.
- [AC-4] A member who tries to register for a full event sees "This event is full", and no new registration record is created.
- [AC-5] A member who cancels their registration sees a cancellation confirmation, and their registration is no longer active.
- [AC-6] A club organizer who creates an event with valid information sees the new event in their club's event list.
- [AC-7] A club organizer who edits their own event sees the updated information on the event details page.
- [AC-8] A regular member who tries to edit or cancel an event sees an access denied response, and the event remains unchanged in the database.

### Slice 1: sign-in and published events list
- [AC-9] A registered user who enters a valid email and password sees the events list after signing in, and an authenticated session is created.
- [AC-10] A user who enters an incorrect email or password sees an error message, and no authenticated session is created.
- [AC-11] An unauthenticated visitor who tries to access a protected action or route (such as registering for an event) is redirected to the login page or receives an HTTP 401 response.

## Traceability
<!-- Filled in from Exercise 3 onward: each AC id, and the test that names it. -->
| Criterion | Test |
| --- | --- |
| AC-1 | GetPublishedEventsAsync_ReturnsOnlyPublishedEvents_AC_1, GetPublishedEventsAsync_EmptyWhenNoPublishedEvents_AC_1 |

## Spec vs result
<!-- After the agent builds the slice: which criteria passed, which it missed or reinterpreted, and what you changed in this spec because of it. -->
- AC-1 passed: Published events list displays title, date, location, and available places, while unpublished events are excluded and empty state is handled correctly.

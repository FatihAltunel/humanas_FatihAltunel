# Submission write-up

Copy this file, fill it in, and submit it alongside your code. Short,
specific answers are better than long, general ones.

## 1. The gaps you filled in

The brief left three things unspecified: required vs. optional fields,
whether repeat links are reused or reissued, and the shape of the
shareable ID. Walk us through the calls you made on each, and why.

_Your answer:_

Name and Headline are strictly required (a profile lacks core identity without them). Skills is optional and defaults to an empty array. A user might want to scaffold a profile quickly during onboarding and add skills later; forcing them to enter a skill creates unnecessary friction.

Generating a link creates a new, unique ID every time. I treated this system as a "snapshot" or Pastebin-like service. Users might want to share different instances of their profile for different contexts or audiences.

I used a 96-bit cryptographically random Base64 URL-safe string (replacing + and /, removing = padding). Standard GUIDs are too long and aesthetically unappealing for shareable URLs. This approach provides a short, clean, URL-friendly ID with sufficient entropy to prevent collisions in this scope.

## 2. What's next

If you had one more day on this, what's the first thing you'd do, and
why that thing first?

_Your answer:_

The very first thing I would add is Persistence. Currently, the ConcurrentDictionary is volatile; a server restart means complete data loss. I would integrate PostgreSQL using Entity Framework Core.

With the rest of the day, I would focus on reliability, adding integration tests using xUnit and Testcontainers to verify the API boundaries and database interactions. While a caching layer (like Redis) might be useful eventually, I would intentionally exclude it at this stage to avoid over-engineering. In a 24-hour window, ensuring data persistence and test coverage is far more critical than premature read optimization.

## 3. AI tools

Did you use AI tools while building this (Copilot, ChatGPT, Claude,
etc.)? If yes — what did you use them for, and was there anything an AI
suggested that you changed or rejected, and why? If no, that's fine —
just say so.

_Your answer:_

Yes, I used an AI assistant (Codex) extensively as a pair programmer. I used it for two primary purposes: generating the actual C# code/boilerplate, and doing architectural comparisons to evaluate different approaches before finalizing my design.

While the AI generated the syntax based on my prompts, I maintained control over the technical decisions and actively rejected some of its initial suggestions:

The AI (Codex) initially suggested making the Skills array required. I rejected this because forcing users to enter skills immediately creates unnecessary onboarding friction; it's better left optional.

It proposed a classic, slightly over-engineered folder structure (creating separate Contracts, Models, and Services directories). I rejected this in favor of grouping the highly cohesive record types into a single Models.cs file. This avoids folder bloat and embraces the lightweight philosophy of a true Minimal API.

## 4. Optional — skip freely, no penalty either way

If Humanas had to onboard 10,000 new profiles overnight and only had
capacity to manually review 1% of them, how would you decide which 1%?
There's no single right answer here — we're curious how you think, not
what you conclude.

_Your answer:_

Drawing from my background in Explainable AI (XAI) and data engineering, I would use a hybrid algorithmic approach rather than random guessing:

Anomaly & Outlier Detection (0.8%): I'd run a lightweight unsupervised ML model (like Isolation Forest) or strict heuristic filters to flag extreme outliers. For instance: profiles with 100+ skills, suspiciously high text entropy in names (e.g., gibberish like "asdfgh"), or contradictory data. These are the profiles most likely to be spam, bots, or problematic.

Stratified Random Sampling (0.2%): I'd randomly select profiles from the "normal/healthy" cluster. This acts as a control group to ensure our automated filters aren't missing subtle issues and helps establish a baseline for data quality.
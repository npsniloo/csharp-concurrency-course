# C# Concurrency Course: Demo Code

Demo code for my video series on **concurrency in C#**, written for backend developers.

The series answers three questions:

- **When** should you use concurrency?
- **How** do you use it correctly?
- **Which mistakes** should you avoid in production?

Every lesson has a small console project that you can run and change while you watch the video.

## Lessons

| # | Lesson | Folder | Video |
|---|--------|--------|-------|
| 1 | What is Concurrency? | [`01-what-is-concurrency`](./01-what-is-concurrency) | [Watch](https://youtube.com/REPLACE_WITH_VIDEO_LINK) |
| 2 | Threads | `02-threads` | Coming soon |
| 3 | Thread Pool & Tasks | `03-thread-pool-and-tasks` | Coming soon |
| 4 | Async/Await Internals | `04-async-await-internals` | Coming soon |

Playlist: [Concurrency in C#](https://youtu.be/0K-WfuemvhI)

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 8.0 or later
- Any editor: Visual Studio, VS Code or JetBrains Rider

## How to run a lesson

```bash
git clone https://github.com/npsniloo/csharp-concurrency-course.git
cd csharp-concurrency-course/01-what-is-concurrency
dotnet run
```

Each lesson folder is its own project, so you can run lessons one at a time.

## A note about timings

Lesson 1 prints elapsed times (for example about 3000 ms for sequential code and about 1000 ms for concurrent code). Your numbers will differ slightly from the video, depending on your machine and what else is running. The important part is the difference between them, not the exact values.

## Questions and feedback

If something doesn't run or doesn't make sense, open an [issue](../../issues) and include your .NET version and the lesson number.

<!-- Add this section when the Persian course is published:
## Persian course
A full Persian-language course is available on Maktabkhooneh: REPLACE_WITH_COURSE_LINK
-->

## License

[MIT](./LICENSE)
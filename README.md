# WinUI 3 Client

The Windows desktop client for a longform social media platform: users and tiers, posts and collections of posts, threaded remarks, reactions and notifications.

The front end was later rewritten as a SolidJS and TypeScript web client, which is where the work continued and improved: typed store, context and component layers. That version is in [SolidTS_Client](https://github.com/Zyadelb/SolidTS_Client)-.

## Status

The UI is built out: navigation, page layouts, styling and the window behaviour all work. The screens render mock data hardcoded in XAML. Backend integration was not wired up before the rewrite, so LoadPosts in FeedPage.xaml.cs carries the intended query as a TODO rather than a live call.

The source was added to GitHub in December 2026.

## Screens

- *Feed*: posts from subscribed categories, newest first
- *Post detail*: a single post with its threaded remarks
- *Bookmarks*: saved posts
- *Categories* and *Category feed*: browse categories and the posts inside one
- *Mirror*: the user's own posts
- *Chat*: direct messages
- *Profile* and *Profile browse*: your profile, and other users'
- *Settings*

## Stack

- C# and XAML, .NET 8
- WinUI 3 on the Windows App SDK 1.8
- MSIX packaging, targeting x86, x64 and ARM64
- Win32 window subclassing in MainWindow to enforce a minimum window size

## Related

- [app_server](https://github.com/Zyadelb/app_server): the Postgres schema
- [websocket_server](https://github.com/Zyadelb/websocket_server): the chat and calling server, in Odin
- [SolidTS_Client](../SolidTS_Client): the SolidJS rewrite of this client

## Running it

Open WindowsClient.slnx in Visual Studio with the Windows App SDK workload installed, then build and run the WindowsClient project. It needs Windows 10 version 1809 or later.

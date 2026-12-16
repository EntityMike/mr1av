# The update notice reads GitHub's latest release, and tags are plain versions

At startup the viewer asks GitHub's API for this repo's latest release (`/releases/latest`, which skips drafts and pre-releases) and reads its tag as a version exactly as written, such as `1.4.0`. Nothing is stripped first, so a tag such as `v1.4.0` isn't a version and shows no notice.

This is hard to change later, because every copy already downloaded keeps checking the way it was built to. Moving releases off GitHub or tagging them differently would leave players on older versions with no notice, or a wrong one, and they're the ones who need it.

## Considered Options

- **Stripping a leading `v`.** Rejected: it would only help copies from 1.4.0 on. Versions 1.0.0 to 1.3.0 can't read a `v` tag at all, so tags have to stay plain anyway.
- **Keeping Octokit,** which 1.0.0 to 1.3.0 used. Rejected: it's a whole GitHub library for one request that .NET's own `HttpClient` and a regex for the tag can handle.

## Consequences

- Don't publish pre-releases. Versions 1.0.0 to 1.3.0 take the newest release of any kind, so they'd offer players a pre-release, or show no notice if its tag isn't a plain version.
- A release's tag has to match the version the viewer is built as, or the notice is wrong.

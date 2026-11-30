namespace Bonbon.Proton.Drive.Tests.Infrastructure;

internal static class DriveJsonFixtures
{
    public const string FileNode = """
        {
          "uid": "file-uid",
          "parentUid": "parent-uid",
          "name": { "ok": true, "value": "report.txt" },
          "keyAuthor": { "ok": true, "value": "user@example.com" },
          "nameAuthor": { "ok": true, "value": "user@example.com" },
          "directRole": "admin",
          "ownedBy": { "email": "user@example.com" },
          "type": "file",
          "mediaType": "text/plain",
          "isShared": false,
          "isSharedByUrl": false,
          "creationTime": "2026-02-24T19:24:32.000Z",
          "modificationTime": "2026-02-24T20:24:32.000Z",
          "totalStorageSize": 1024,
          "activeRevision": {
            "uid": "revision-uid",
            "state": "active",
            "creationTime": "2026-02-24T19:24:32.000Z",
            "contentAuthor": { "ok": true, "value": "user@example.com" },
            "storageSize": 0,
            "isImported": false,
            "claimedDigests": { "sha1Verified": false }
          },
          "treeEventScopeId": "scope-uid"
        }
        """;

    public const string FolderNode = """
        {
          "uid": "folder-uid",
          "parentUid": "parent-uid",
          "name": { "ok": true, "value": "Documents" },
          "directRole": "admin",
          "ownedBy": { "email": "user@example.com" },
          "type": "folder",
          "isShared": true,
          "isSharedByUrl": false,
          "creationTime": "2026-02-24T19:24:32.000Z",
          "modificationTime": "2026-02-24T19:24:32.000Z",
          "folder": { "isImported": false },
          "treeEventScopeId": "scope-uid"
        }
        """;

    public const string UndecryptableNameNode = """
        {
          "uid": "file-uid",
          "name": { "ok": false },
          "type": "file"
        }
        """;

    public const string Sections = """
        [
          { "path": "/my-files" },
          { "path": "/devices" },
          { "path": "/shared-by-me" },
          { "path": "/shared-with-me" }
        ]
        """;

    public const string Size = """{ "size": 443728763, "numberOfDescendants": 19 }""";

    public const string VersionOutput = """
        Proton Drive CLI cli-drive@0.9.0+75612299
        Proton Drive SDK js@0.22.2+75612299
        You are running the latest version.
        """;

    public const string OutdatedVersionOutput = """
        Proton Drive CLI cli-drive@0.9.0+75612299
        Proton Drive SDK js@0.22.2+75612299
        A new version is available: 0.10.0
        """;
}

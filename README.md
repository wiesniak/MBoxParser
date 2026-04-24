# MBoxParser

Tiny command-line utility for parsing Gmail mbox export files and extracting individual emails with attachments. Handles large files with streaming parser, automatic conflict resolution, and logging.

## Requirements

- .NET 10.0 or later

## Installation

```bash
git clone https://github.com/wiesniak/MBoxParser.git
cd MBoxParser
dotnet build -c Release
```

## Usage

```bash
MBoxParser <input_mbox_file> <output_directory>
```

### Parameters

| Parameter | Description |
|-----------|-------------|
| `input_mbox_file` | Path to the Gmail mbox export file |
| `output_directory` | Directory where emails will be extracted |

### Example

```bash
MBoxParser ./emails.mbox ./extracted_emails
```

## Output Structure

```
extracted_emails/
├── mbox_parser.log
├── 2024/
│   ├── 01/
│   │   ├── 15-143000_Important_Project_Meeting_000000_a1b2c3d4/
│   │   │   ├── email.txt
│   │   │   ├── proposal.pdf
│   │   │   ├── budget_forecast.xlsx
│   │   │   └── notes_2.docx
│   │   │
│   │   └── 15-150530_Re_Team_Sync_000001_e5f6g7h8/
│   │       ├── email.txt
│   │       ├── presentation.pptx
│   │       ├── presentation_2.pptx
│   │       └── attendees.csv
│   │
│   └── 02/
│       └── 03-091200_No_Subject_000002_i9j0k1l2/
│           ├── email.txt
│           └── screenshot.png
│
└── 2023/
    └── 12/
        └── 25-220000_Holiday_Greetings_000003_j2k3l4m5/
            ├── email.txt
            └── card.gif
```

### Email File Format

Each `email.txt` contains:

```
From: sender@example.com
To: recipient@example.com
Cc: cc@example.com
Subject: Email Subject
Date: 2024-01-15 14:30:00

Email body content here...
```

## Directory Organization

Emails organized hierarchically by date: `YYYY/MM/dd-HHmmss_subject_sequence_id/`

- **YYYY**: Email year (e.g., `2024`)
- **MM**: Email month (e.g., `01` for January)
- **dd**: Email day (e.g., `15`)
- **HHmmss**: Time (hour-minute-second)
- **subject**: Email subject (sanitized, max 100 chars)
- **sequence**: 6-digit index for chronological ordering
- **id**: 8-character unique identifier for collision prevention

## Directory Naming Convention

Invalid filesystem characters in subjects are replaced with underscores.

## Attachment Handling

- **Name Conflicts**: Automatically resolved with sequence numbers
  - `document.pdf` → `document_2.pdf` → `document_3.pdf`
- **No Filename**: Generated as `attachment_{guid}`
- **Encoding**: All attachments decoded to proper binary format

## Logging

Log file `mbox_parser.log` contains:

```
[INFO] 2024-01-15 14:30:00 - MBox Parser started
[INFO] 2024-01-15 14:30:00 - Input: ./emails.mbox
[INFO] 2024-01-15 14:30:00 - Output: ./extracted_emails
[INFO] 2024-01-15 14:30:01 - Processing message 1: Important Meeting
[INFO] 2024-01-15 14:30:01 - Saved email content to 2024/01/15-143000_Important_Project_Meeting_000000_a1b2c3d4/email.txt
[INFO] 2024-01-15 14:30:01 - Extracted attachment: proposal.pdf
[INFO] 2024-01-15 14:30:02 - Processing message 2: Team Sync
[ERROR] 2024-01-15 14:30:03 - Failed to extract attachment notes.doc: Unsupported format
[INFO] 2024-01-15 14:30:04 - Successfully processed 2 messages
[INFO] 2024-01-15 14:30:04 - MBox Parser completed
```

## Performance Notes

- Streaming parser prevents memory exhaustion on multi-GB files
- Each email processed independently for fault tolerance
- Async I/O for attachment extraction

## Limitations

- Supports standard mbox format only
- Inline images/embedded content extracted as attachments
- Does not preserve Gmail labels or folder structure
- Email threading not preserved
- Weird attachment names with special characters can break processing

## License

MIT

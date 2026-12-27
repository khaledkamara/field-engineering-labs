# Field Engineering: the labs

Starter code for the labs in **Field Engineering**, the second volume of the series *From Software Developer To*,
by The Architect. The book is about the move from software developer to forward deployed engineer: the engineer
who works inside one customer until the software does what that customer needs.

The book follows Nour, a forward deployed engineer at Rasikh AI, an invented AI platform company, through three
customers. The workbook that goes with it has a guide and labs for every chapter, and its engagement labs follow a
customer of their own, Nakhla Dates, an invented date-packing and export company. Most labs are done on paper. The
ones that ask you to write or run code start here.

The book's preview site, with what each chapter covers and a sample, is in [`docs`](docs/).

## What is in this repository

| Folder | What it holds |
|---|---|
| [`C#`](C%23/) | The labs the workbook writes in C# on .NET 8: services, guards, pipelines, connectors. Start here. |
| [`Python`](Python/) | The labs the workbook writes in Python: data work, measurement and evaluation |
| [`Notes`](Notes/) | Notes for every lab: how the labs work, the lab map and the engagement journal |

Each lab has one folder, named after the chapter and the lab, such as `Ch07-Lab7.2-Twice-Is-Once`. Every folder
runs on its own. Each lab is in the language the workbook prints it in, so the workbook's steps work as written.

## How a lab works

1. Read the chapter in the book, then the lab in the workbook. The customer pack is printed there in full.
2. Do the parts on paper first. Most labs ask for a decision before any code.
3. Open the lab's folder and read its README. It says what is there and which parts are yours.
4. Run the starter. Most print something wrong or stop with a `TODO`: that is where the lab starts.
5. Write the decision note in your engagement journal ([template](Notes/engagement-journal-template.md)).

There are no answers here. The worked answers, the guides and the chapter summaries are in the workbook.

## Everything is invented

Nakhla Dates, Rasikh AI, their people, buyers, partners, shipments and numbers are invented for the book. So are
the rules in the packs: real requirements differ and change. Email addresses use the reserved `.example` domain,
and no lab calls anything outside your own machine.

## License

The code in this repository is MIT licensed: see [LICENSE](LICENSE). Use it, change it, copy it into your own
projects.

The book *Field Engineering* and its workbook are not part of this repository and are **not** covered by the MIT
license. Their text, labs, answers and figures are copyright of the author, all rights reserved. The same goes for
the text and figures of the preview site in `docs`.

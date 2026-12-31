namespace MyPublisher.MyExtension.MyAppDomain;

table 50150 "Dep Table"
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Mode; Option) { OptionMembers = "None","Allow deletion",Match; }
    }

    procedure SetMode(Mode: Option "None","Allow deletion",Match)
    begin
    end;
}

page 50150 "Dep Page"
{
    SourceTable = "Dep Table";
}

report 50150 "Dep Report"
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(DepItem; "Dep Table") { }
    }
}

codeunit 50150 "Dep Codeunit"
{
    procedure SetMode(Mode: Option "None","Allow deletion",Match)
    begin
    end;

    procedure IsMode(Mode: Option "None","Allow deletion",Match): Boolean
    begin
    end;

    procedure GetEntryNo(Mode: Option "None","Allow deletion",Match): Integer
    begin
    end;
}

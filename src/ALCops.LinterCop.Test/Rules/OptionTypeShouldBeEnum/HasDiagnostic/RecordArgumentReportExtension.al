reportextension 50100 MyReportExtension extends MyTableReport
{
    dataset
    {
        modify(MyItem)
        {
            trigger OnBeforePreDataItem()
            var
                [|ProcMode|]: Option "None","Allow deletion",Match;
                [|FilterMode|]: Option "None","Allow deletion",Match;
            begin
                MyItem.SetMode(ProcMode);
                MyItem.SetRange(Mode, FilterMode);
            end;
        }
        add(MyItem)
        {
            column(EntryNo; "Entry No.") { }
        }
    }
}

table 50150 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Mode; Integer) { }
    }

    procedure SetMode(Mode: Integer)
    begin
    end;
}

report 50150 MyTableReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyItem; MyTable) { }
    }
}

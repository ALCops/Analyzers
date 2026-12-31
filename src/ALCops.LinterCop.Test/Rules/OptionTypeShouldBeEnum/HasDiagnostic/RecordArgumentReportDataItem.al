report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyItem; MyTable)
        {
            trigger OnPreDataItem()
            var
                [|ProcMode|]: Option "None","Allow deletion",Match;
                [|FilterMode|]: Option "None","Allow deletion",Match;
            begin
                MyItem.SetMode(ProcMode);
                MyItem.SetRange(Mode, FilterMode);
            end;

            trigger OnAfterGetRecord()
            var
                [|BareProcMode|]: Option "None","Allow deletion",Match;
                [|BareFilterMode|]: Option "None","Allow deletion",Match;
            begin
                SetMode(BareProcMode);
                SetRange(Mode, BareFilterMode);
            end;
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

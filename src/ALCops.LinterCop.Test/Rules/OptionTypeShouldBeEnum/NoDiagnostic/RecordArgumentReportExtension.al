reportextension 50100 MyReportExtension extends "Dep Report"
{
    dataset
    {
        modify(DepItem)
        {
            trigger OnBeforePreDataItem()
            var
                [|ProcMode|]: Option "None","Allow deletion",Match;
                [|FilterMode|]: Option "None","Allow deletion",Match;
            begin
                DepItem.SetMode(ProcMode);
                DepItem.SetRange(Mode, FilterMode);
            end;
        }
        add(DepItem)
        {
            column(EntryNo; "Entry No.") { }
        }
    }
}

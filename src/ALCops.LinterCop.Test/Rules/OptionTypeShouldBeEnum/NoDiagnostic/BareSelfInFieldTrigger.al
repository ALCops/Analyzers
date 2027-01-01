tableextension 50100 MyTableExtension extends "Dep Table"
{
    fields
    {
        field(50100; MyExtField; Integer)
        {
            trigger OnValidate()
            var
                [|FilterMode|]: Option "None","Allow deletion",Match;
            begin
                SetRange(Mode, FilterMode);
            end;
        }
    }
}

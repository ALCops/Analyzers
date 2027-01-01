table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer)
        {
            trigger OnValidate()
            begin
                if [|Count() = 1|] then;
            end;
        }
    }
}

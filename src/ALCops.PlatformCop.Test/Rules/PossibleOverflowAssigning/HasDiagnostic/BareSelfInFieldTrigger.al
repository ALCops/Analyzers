table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            trigger OnValidate()
            begin
                Get([|'ABCDEFGHIJKLMNOPQRSTU'|]); // 21 characters, exceeds Code[20]
            end;
        }
    }
}

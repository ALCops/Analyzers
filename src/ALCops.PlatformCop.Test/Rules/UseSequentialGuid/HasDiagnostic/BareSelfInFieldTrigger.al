table 50100 MyTable
{
    fields
    {
        field(1; "Primary Key"; Guid)
        {
            trigger OnValidate()
            begin
                "Primary Key" := [|CreateGuid()|];
                Validate("Primary Key", [|CreateGuid()|]);
            end;
        }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}

table 50100 MySetup
{
    fields
    {
        field(1; "Primary Key"; Code[10])
        {
            trigger OnValidate()
            begin
                [|SetLoadFields(Description)|];
                Get();
                Message(Description);
            end;
        }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}

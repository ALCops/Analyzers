table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    trigger OnInsert()
    begin
        "My Procedure2"();
    end;

    internal procedure [|"My Procedure2"|](): Text
    begin
    end;
}

tableextension 50100 MyTableExtension extends MyTable
{
    procedure Caller()
    begin
        "My Procedure"();
    end;

    internal procedure [|"My Procedure"|](): Text
    begin
    end;
}

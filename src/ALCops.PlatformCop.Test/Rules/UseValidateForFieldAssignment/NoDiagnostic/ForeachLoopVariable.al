table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    procedure MyProcedure()
    var
        Descriptions: List of [Text[100]];
    begin
        foreach [|Description|] in Descriptions do;
    end;
}

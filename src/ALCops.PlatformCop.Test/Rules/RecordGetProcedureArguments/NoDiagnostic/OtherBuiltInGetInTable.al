table 50100 MyTable
{
    fields
    {
        field(1; "Object Type"; Option) { OptionMembers = Table,Report; }
        field(2; "Object ID"; Integer) { }
    }

    keys
    {
        key(PK; "Object Type", "Object ID") { }
    }

    procedure MyProcedure()
    var
        MyList: List of [Text];
        MyDictionary: Dictionary of [Text, Text];
        MyJsonObject: JsonObject;
        MyJsonToken: JsonToken;
        MyRecordRef: RecordRef;
        MyText: Text;
    begin
        MyText := [|MyList.Get(1)|];
        MyText := [|MyDictionary.Get('A')|];
        if [|MyJsonObject.Get('A', MyJsonToken)|] then;
        if [|MyRecordRef.Get(Rec.RecordId())|] then;
    end;
}

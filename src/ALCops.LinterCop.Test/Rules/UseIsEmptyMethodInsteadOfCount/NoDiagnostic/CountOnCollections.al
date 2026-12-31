codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyList: List of [Integer];
        MyDictionary: Dictionary of [Integer, Text];
    begin
        if [|MyList.Count() = 0|] then;
        if [|MyList.Count = 0|] then;
        if [|MyDictionary.Count() = 0|] then;
    end;
}

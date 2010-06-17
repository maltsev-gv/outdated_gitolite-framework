<?xml version="1.0" encoding="utf-8"?>
<x:stylesheet version="1.0" xmlns:x="http://www.w3.org/1999/XSL/Transform" xmlns="http://iiko.ru/Doc.xsd">
  <x:output method="xml" indent="yes"/>

  <x:template match="@*|node()">
    <x:copy>
      <x:apply-templates select="@*|node()"/>
    </x:copy>
  </x:template>

  <x:template match="line">
    <fill symbols="{@symbols}">
      <np />
    </fill>
  </x:template>

  <x:template match="linecell">
    <c colspan="0">
      <fill symbols="{@symbols}">
        <np />
      </fill>
    </c>
  </x:template>

  <x:template match="pair">
    <table>
      <columns>
        <x:if test="@fit='left'">
          <column align="left" autowidth="" />
          <column align="right" />
        </x:if>
        <x:if test="@fit='right'">
          <column align="left" />
          <column align="right" autowidth="" />
        </x:if>
      </columns>
      <cells>
        <ct>
          <x:value-of select="@left" />
        </ct>
        <ct>
          <x:value-of select="@right" />
        </ct>
      </cells>
    </table>
  </x:template>

  <x:template match="leftpair">
    <table>
      <columns>
        <column align="left" autowidth="" />
        <column align="left" />
      </columns>
      <cells>
        <ct>
          <x:value-of select="@left" />
        </ct>
        <ct>
          <x:value-of select="@right" />
        </ct>
      </cells>
    </table>
  </x:template>

</x:stylesheet>
